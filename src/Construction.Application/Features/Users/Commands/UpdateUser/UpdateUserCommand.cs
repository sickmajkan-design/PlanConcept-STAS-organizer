using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Application.Common.Security;
using Construction.Application.Features.Finance;
using Construction.Application.Features.Users.Models;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.Users.Commands.UpdateUser;

/// <summary>
/// Changes an account's email, role or employee link.
///
/// Active/inactive is deliberately not here — offboarding goes through its own
/// endpoint so the intent is explicit in the audit trail and so it can carry
/// the session revocation that a field update would not.
/// </summary>
public record UpdateUserCommand : IRequest<UserDto>
{
    public Guid Id { get; init; }

    public string Email { get; init; } = null!;

    public UserRole Role { get; init; }

    public Guid? EmployeeId { get; init; }

    /// <summary>
    /// See the remarks on <c>CreateUserCommand.CustomerId</c> — required for
    /// and exclusive to <see cref="UserRole.Customer"/>.
    /// </summary>
    public Guid? CustomerId { get; init; }

    /// <summary>
    /// Days of warning this admin wants before a document lapses. Null keeps
    /// the system default. Ignored for roles that never receive the
    /// reminder — set it if you like, but nothing reads it.
    /// </summary>
    public int? DocumentExpiryReminderDays { get; init; }

    /// <summary>
    /// Whether this account may see a customer's tax ID, registration number
    /// and VAT number. Only a SuperAdmin caller may actually change this —
    /// see the handler — so anyone else's request simply leaves it as it was.
    /// </summary>
    public bool CanViewCustomerTaxDetails { get; init; }

    /// <summary>
    /// How much of the company's money this account may see. Null leaves it as
    /// it was; only a SuperAdmin caller may change it — see the handler.
    /// </summary>
    public FinanceAccess? FinanceAccess { get; init; }

    /// <summary>
    /// Whether this account may open the book of money. Null leaves it as it was; only a SuperAdmin caller may
    /// change it — see the handler.
    /// </summary>
    public bool? BookAccess { get; init; }

    /// <summary>Lets a foreman move people within their business unit. Ignored for any other role.</summary>
    public bool? CanPlan { get; init; }
}

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email is not a valid email address.")
            .MaximumLength(256);

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Role is not a known role.");

        RuleFor(x => x.DocumentExpiryReminderDays)
            .GreaterThan(0).WithMessage("The reminder window must be at least 1 day.")
            .LessThanOrEqualTo(365).WithMessage("The reminder window must be at most 365 days.")
            .When(x => x.DocumentExpiryReminderDays is not null);

        RuleFor(x => x.CustomerId)
            .NotNull().WithMessage("A customer account must be linked to a customer.")
            .When(x => x.Role == UserRole.Customer);

        RuleFor(x => x.CustomerId)
            .Null().WithMessage("Only a customer account may be linked to a customer.")
            .When(x => x.Role != UserRole.Customer);

        RuleFor(x => x.EmployeeId)
            .Null().WithMessage("A customer account may not be linked to an employee.")
            .When(x => x.Role == UserRole.Customer);
    }
}

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public UpdateUserCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var callerRole = _currentUserService.Role
            ?? throw new UnauthorizedException("User is not authenticated.");

        var user = await _context.Users
            .Include(u => u.Employee)
            .Include(u => u.Customer)
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("User", request.Id);

        // Both sides are checked: the role the account holds now, and the role
        // it would hold afterwards. Checking only one would let an Admin
        // promote a Worker to Super Admin, or edit an account above them.
        RoleAdministration.EnsureCanManage(callerRole, user.Role);
        RoleAdministration.EnsureCanAssign(callerRole, request.Role);

        var roleChanged = user.Role != request.Role;

        if (roleChanged && user.Id == _currentUserService.UserId)
        {
            throw new ConflictException("You cannot change your own role.");
        }

        if (roleChanged && user.Role == UserRole.SuperAdmin)
        {
            await EnsureAnotherSuperAdminRemainsAsync(user.Id, cancellationToken);
        }

        var email = request.Email.Trim().ToLowerInvariant();

        // Whoever holds the e-mail can reset the password, so changing it is taking the account.
        if (email != user.Email && user.Id != _currentUserService.UserId)
        {
            await RoleAdministration.EnsureSeesNoMoreAsync(_context, _currentUserService, user, cancellationToken);
        }

        if (email != user.Email &&
            await _context.Users.AnyAsync(u => u.Email == email && u.Id != user.Id, cancellationToken))
        {
            throw new ConflictException($"An account for '{email}' already exists.");
        }

        user.Email = email;
        user.Role = request.Role;
        user.Employee = await ResolveEmployeeAsync(user, request.EmployeeId, cancellationToken);

        if (user.Employee?.Type == EmployeeType.Subcontractor)
        {
            Employees.Commands.ContractorRules.EnsureWorker(request.Role, null);
        }

        user.EmployeeId = user.Employee?.Id;
        user.Customer = await ResolveCustomerAsync(request.CustomerId, cancellationToken);
        user.CustomerId = user.Customer?.Id;
        user.DocumentExpiryReminderDays = request.DocumentExpiryReminderDays;

        // Only a SuperAdmin may hand out (or take back) the tax-details grant
        // — an Admin managing another account's email or role must not be
        // able to smuggle this through on the same request.
        if (callerRole == UserRole.SuperAdmin)
        {
            user.CanViewCustomerTaxDetails = request.CanViewCustomerTaxDetails;

            // A SuperAdmin already sees everything; a stored value on that
            // account would only ever mislead the next reader of the row.
            if (request.FinanceAccess is { } financeAccess && user.Role != UserRole.SuperAdmin)
            {
                if (financeAccess != FinanceAccess.None && !FinanceRules.CanBeGranted(user.Role))
                {
                    throw new ConflictException(
                        "Figures in euro cannot be shown to a worker or customer account.");
                }

                user.FinanceAccess = financeAccess;
            }

            if (request.BookAccess is { } bookAccess && user.Role != UserRole.SuperAdmin)
            {
                if (bookAccess && !FinanceRules.CanBeGranted(user.Role))
                {
                    throw new ConflictException(
                        "The book of money cannot be opened to a worker or customer account.");
                }

                user.BookAccess = bookAccess;
            }
        }

        if (request.CanPlan is { } canPlan)
        {
            user.CanPlan = canPlan;
        }

        // Only a foreman holds this grant; any other role either already can or never may.
        if (user.Role != UserRole.Foreman)
        {
            user.CanPlan = false;
        }

        // Moving an account to a role that may not hold the grant takes it away.
        if (!FinanceRules.CanBeGranted(user.Role))
        {
            user.FinanceAccess = FinanceAccess.None;
            user.BookAccess = false;
        }

        if (roleChanged)
        {
            // Revoking the refresh tokens forces a fresh sign-in. It does not
            // touch the access token already issued — that is refused on its
            // next request by TokenAccountValidation, which compares its role
            // to the one saved here.
            await RevokeSessionsAsync(user.Id, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return UserMapping.ToDto(user);
    }

    private async Task<Employee?> ResolveEmployeeAsync(
        User user,
        Guid? employeeId,
        CancellationToken cancellationToken)
    {
        if (employeeId is not { } id)
        {
            return null;
        }

        if (user.EmployeeId == id)
        {
            return user.Employee;
        }

        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), id);

        if (await _context.Users.AnyAsync(u => u.EmployeeId == id && u.Id != user.Id, cancellationToken))
        {
            throw new ConflictException(
                $"{employee.FirstName} {employee.LastName} already has an account.");
        }

        return employee;
    }

    private async Task<Customer?> ResolveCustomerAsync(Guid? customerId, CancellationToken cancellationToken)
    {
        if (customerId is not { } id)
        {
            return null;
        }

        return await _context.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new NotFoundException(nameof(Customer), id);
    }

    private async Task RevokeSessionsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var utcNow = _dateTimeProvider.UtcNow;

        var activeTokens = await _context.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.RevokedAt == null && rt.ExpiresAt > utcNow)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
        {
            token.RevokedAt = utcNow;
            token.RevokedByIp = _currentUserService.IpAddress;
        }
    }

    private async Task EnsureAnotherSuperAdminRemainsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var othersRemain = await _context.Users
            .AnyAsync(u => u.Id != userId && u.Role == UserRole.SuperAdmin && u.IsActive, cancellationToken);

        if (!othersRemain)
        {
            throw new ConflictException(
                "This is the only active Super Admin. Promote another account first.");
        }
    }
}
