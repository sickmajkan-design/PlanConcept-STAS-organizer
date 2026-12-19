using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Tools.Commands;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.Employees.Commands.DeleteEmployee;

/// <summary>
/// Soft-deletes an employee (the persistence layer converts the delete into
/// IsDeleted = true). Any linked user account is deactivated and its sessions
/// revoked so a removed employee can no longer sign in.
/// </summary>
public record DeleteEmployeeCommand(Guid Id) : IRequest;

public class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;

    public DeleteEmployeeCommandHandler(
        IApplicationDbContext context,
        IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await _context.Employees
            .Include(e => e.User)
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), request.Id);

        _context.Employees.Remove(employee);

        // What the person was holding goes back to the pool. Left alone, the tool or vehicle would stay "assigned" to
        // somebody who no longer exists, and nobody could be given it.
        var tools = await _context.Tools.Where(t => t.AssignedEmployeeId == employee.Id).ToListAsync(cancellationToken);

        foreach (var tool in tools)
        {
            tool.AssignedEmployeeId = null;
            tool.AssignedEmployee = null;
            ToolRules.RecomputeStatus(tool);
        }

        var vehicles = await _context.Vehicles.Where(v => v.AssignedEmployeeId == employee.Id).ToListAsync(cancellationToken);

        foreach (var vehicle in vehicles)
        {
            vehicle.AssignedEmployeeId = null;
            vehicle.AssignedEmployee = null;

            if (vehicle.Status == VehicleStatus.Assigned)
            {
                vehicle.Status = VehicleStatus.Available;
            }
        }

        if (employee.User is { } user)
        {
            user.IsActive = false;

            var utcNow = _dateTimeProvider.UtcNow;

            var activeTokens = await _context.RefreshTokens
                .Where(rt => rt.UserId == user.Id && rt.RevokedAt == null && rt.ExpiresAt > utcNow)
                .ToListAsync(cancellationToken);

            foreach (var token in activeTokens)
            {
                token.RevokedAt = utcNow;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
