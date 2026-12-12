using Construction.Application.Common.Behaviours;
using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.Costs.Commands.DeleteCostRecord;

// Removing a recorded amount, for the four ledgers. Each narrows the query
// before reading, so a record belonging to something the caller cannot see
// answers 404 rather than 403 — a 403 would confirm that a guessed id is real.

public record DeleteVehicleExpenseCommand(Guid Id) : IRequest;

public class DeleteVehicleExpenseCommandHandler
    : IRequestHandler<DeleteVehicleExpenseCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteVehicleExpenseCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task Handle(
        DeleteVehicleExpenseCommand request,
        CancellationToken cancellationToken)
    {
        if (!CostRules.CanDeleteSpending(_currentUserService.Role))
        {
            throw new ForbiddenAccessException("You may not remove recorded costs.");
        }

        var expense = await _context.VehicleExpenses
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(VehicleExpense), request.Id);

        _context.VehicleExpenses.Remove(expense);
        await _context.SaveChangesAsync(cancellationToken);
    }
}

public record DeleteEmployeeRateCommand(Guid Id) : IRequest;

public class DeleteEmployeeRateCommandHandler : IRequestHandler<DeleteEmployeeRateCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteEmployeeRateCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task Handle(
        DeleteEmployeeRateCommand request,
        CancellationToken cancellationToken)
    {
        if (!CostRules.CanSetLabourRate(_currentUserService.Role))
        {
            throw new ForbiddenAccessException("You may not remove pay rates.");
        }

        var rate = await _context.EmployeeRates
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(EmployeeRate), request.Id);

        // Deleting the rate that closed a predecessor must not leave that
        // predecessor stuck ending the day before a rate that no longer
        // exists. Reopen it, but only when nothing else has since taken over
        // — a genuine third rate starting after it means somebody deliberately
        // priced that period already, and reopening would silently overlap it.
        var predecessor = await _context.EmployeeRates
            .Where(r => r.EmployeeId == rate.EmployeeId
                && r.Id != rate.Id
                && r.EndDate == rate.StartDate.AddDays(-1))
            .FirstOrDefaultAsync(cancellationToken);

        if (predecessor is not null)
        {
            var somethingElseFollows = await _context.EmployeeRates
                .AnyAsync(
                    r => r.EmployeeId == rate.EmployeeId
                        && r.Id != rate.Id
                        && r.Id != predecessor.Id
                        && r.StartDate > predecessor.EndDate!.Value,
                    cancellationToken);

            if (!somethingElseFollows)
            {
                predecessor.EndDate = null;
            }
        }

        _context.EmployeeRates.Remove(rate);
        await _context.SaveChangesAsync(cancellationToken);
    }
}

/// <summary>
/// Removes a stock movement and puts the quantity back the way it was.
/// </summary>
/// <remarks>
/// The reversal is the whole point. Deleting the row alone would leave the
/// running total holding the effect of a movement that no longer exists, and
/// the stock screen would be quietly wrong with nothing to point at.
/// </remarks>
public record DeleteMaterialMovementCommand(Guid Id) : IRequest;

public class DeleteMaterialMovementCommandHandler
    : IRequestHandler<DeleteMaterialMovementCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public DeleteMaterialMovementCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task Handle(
        DeleteMaterialMovementCommand request,
        CancellationToken cancellationToken)
    {
        if (!CostRules.CanDeleteSpending(_currentUserService.Role))
        {
            throw new ForbiddenAccessException("You may not remove recorded movements.");
        }

        var movement = await _context.MaterialMovements
            .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(MaterialMovement), request.Id);

        var reversal = -movement.SignedQuantity;
        var materialId = movement.MaterialId;
        var utcNow = _dateTimeProvider.UtcNow;

        await _context.ExecuteInTransactionAsync(
            async token =>
            {
                var updated = await _context.Materials
                    .Where(m => m.Id == materialId && m.Quantity + reversal >= 0)
                    .ExecuteUpdateAsync(
                        setters => setters
                            .SetProperty(m => m.Quantity, m => m.Quantity + reversal)
                            .SetProperty(m => m.LastUpdated, utcNow)
                            .SetProperty(m => m.UpdatedAt, utcNow),
                        token);

                if (updated == 0)
                {
                    // Undoing a delivery that has since been issued out would
                    // drive the shelf below zero. The right fix is a
                    // correction, not a rewrite of history.
                    throw new ConflictException(
                        "Undoing that movement would put the stock below zero.");
                }

                _context.MaterialMovements.Remove(movement);
                await _context.SaveChangesAsync(token);
            },
            cancellationToken);
    }
}

public record DeleteFinanceEntryCommand(Guid Id) : IRequest;

public class DeleteFinanceEntryCommandHandler : IRequestHandler<DeleteFinanceEntryCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteFinanceEntryCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task Handle(
        DeleteFinanceEntryCommand request,
        CancellationToken cancellationToken)
    {
        if (!CostRules.CanSetLabourRate(_currentUserService.Role))
        {
            throw new ForbiddenAccessException("You may not remove pay entries.");
        }

        var entry = await _context.FinanceEntries
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(FinanceEntry), request.Id);

        _context.FinanceEntries.Remove(entry);
        await _context.SaveChangesAsync(cancellationToken);
    }
}

public record DeleteToolExpenseCommand(Guid Id) : IRequest;

public class DeleteToolExpenseCommandHandler
    : IRequestHandler<DeleteToolExpenseCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteToolExpenseCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task Handle(
        DeleteToolExpenseCommand request,
        CancellationToken cancellationToken)
    {
        if (!CostRules.CanDeleteSpending(_currentUserService.Role))
        {
            throw new ForbiddenAccessException("You may not remove recorded costs.");
        }

        var expense = await _context.ToolExpenses
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ToolExpense), request.Id);

        _context.ToolExpenses.Remove(expense);
        await _context.SaveChangesAsync(cancellationToken);
    }
}

public record DeleteVehicleRentalRateCommand(Guid Id) : IRequest, IRequiresFullFinance;

public class DeleteVehicleRentalRateCommandHandler : IRequestHandler<DeleteVehicleRentalRateCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteVehicleRentalRateCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task Handle(
        DeleteVehicleRentalRateCommand request,
        CancellationToken cancellationToken)
    {
        if (!CostRules.CanDeleteSpending(_currentUserService.Role))
        {
            throw new ForbiddenAccessException("You may not remove rental rates.");
        }

        var rate = await _context.VehicleRentalRates
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(VehicleRentalRate), request.Id);

        // Same reopening rule as DeleteEmployeeRateCommand: deleting the
        // rate that closed a predecessor must not leave that predecessor
        // stuck ending the day before a rate that no longer exists.
        var predecessor = await _context.VehicleRentalRates
            .Where(r => r.VehicleId == rate.VehicleId
                && r.Id != rate.Id
                && r.EndDate == rate.StartDate.AddDays(-1))
            .FirstOrDefaultAsync(cancellationToken);

        if (predecessor is not null)
        {
            var somethingElseFollows = await _context.VehicleRentalRates
                .AnyAsync(
                    r => r.VehicleId == rate.VehicleId
                        && r.Id != rate.Id
                        && r.Id != predecessor.Id
                        && r.StartDate > predecessor.EndDate!.Value,
                    cancellationToken);

            if (!somethingElseFollows)
            {
                predecessor.EndDate = null;
            }
        }

        _context.VehicleRentalRates.Remove(rate);
        await _context.SaveChangesAsync(cancellationToken);
    }
}

public record DeleteToolRentalRateCommand(Guid Id) : IRequest, IRequiresFullFinance;

public class DeleteToolRentalRateCommandHandler : IRequestHandler<DeleteToolRentalRateCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteToolRentalRateCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task Handle(
        DeleteToolRentalRateCommand request,
        CancellationToken cancellationToken)
    {
        if (!CostRules.CanDeleteSpending(_currentUserService.Role))
        {
            throw new ForbiddenAccessException("You may not remove rental rates.");
        }

        var rate = await _context.ToolRentalRates
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ToolRentalRate), request.Id);

        // Same reopening rule as DeleteVehicleRentalRateCommand: deleting the
        // rate that closed a predecessor must not leave that predecessor
        // stuck ending the day before a rate that no longer exists.
        var predecessor = await _context.ToolRentalRates
            .Where(r => r.ToolId == rate.ToolId
                && r.Id != rate.Id
                && r.EndDate == rate.StartDate.AddDays(-1))
            .FirstOrDefaultAsync(cancellationToken);

        if (predecessor is not null)
        {
            var somethingElseFollows = await _context.ToolRentalRates
                .AnyAsync(
                    r => r.ToolId == rate.ToolId
                        && r.Id != rate.Id
                        && r.Id != predecessor.Id
                        && r.StartDate > predecessor.EndDate!.Value,
                    cancellationToken);

            if (!somethingElseFollows)
            {
                predecessor.EndDate = null;
            }
        }

        _context.ToolRentalRates.Remove(rate);
        await _context.SaveChangesAsync(cancellationToken);
    }
}

public record DeleteGeneralExpenseCommand(Guid Id) : IRequest;

public class DeleteGeneralExpenseCommandHandler : IRequestHandler<DeleteGeneralExpenseCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteGeneralExpenseCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task Handle(
        DeleteGeneralExpenseCommand request,
        CancellationToken cancellationToken)
    {
        if (!CostRules.CanDeleteSpending(_currentUserService.Role))
        {
            throw new ForbiddenAccessException("You may not remove recorded costs.");
        }

        var expense = await _context.GeneralExpenses
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(GeneralExpense), request.Id);

        _context.GeneralExpenses.Remove(expense);
        await _context.SaveChangesAsync(cancellationToken);
    }
}

public record DeleteVehicleRentalOutCommand(Guid Id) : IRequest, IRequiresFullFinance;

public class DeleteVehicleRentalOutCommandHandler : IRequestHandler<DeleteVehicleRentalOutCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteVehicleRentalOutCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task Handle(
        DeleteVehicleRentalOutCommand request,
        CancellationToken cancellationToken)
    {
        if (!CostRules.CanDeleteSpending(_currentUserService.Role))
        {
            throw new ForbiddenAccessException("You may not remove vehicle rentals.");
        }

        var rental = await _context.VehicleRentalsOut
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(VehicleRentalOut), request.Id);

        // Deleting the open loan must not leave the vehicle stuck as
        // RentedOut with nothing left that can now return it. A closed loan
        // already reverted the vehicle when it was returned, so deleting it
        // afterwards must not touch the vehicle's current status.
        if (rental.EndDate is null)
        {
            var vehicle = await _context.Vehicles
                .FirstOrDefaultAsync(v => v.Id == rental.VehicleId, cancellationToken);

            if (vehicle is not null)
            {
                vehicle.Status = VehicleStatus.Available;
            }
        }

        _context.VehicleRentalsOut.Remove(rental);
        await _context.SaveChangesAsync(cancellationToken);
    }
}

public record DeleteToolRentalOutCommand(Guid Id) : IRequest, IRequiresFullFinance;

public class DeleteToolRentalOutCommandHandler : IRequestHandler<DeleteToolRentalOutCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteToolRentalOutCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task Handle(
        DeleteToolRentalOutCommand request,
        CancellationToken cancellationToken)
    {
        if (!CostRules.CanDeleteSpending(_currentUserService.Role))
        {
            throw new ForbiddenAccessException("You may not remove tool rentals.");
        }

        var rental = await _context.ToolRentalsOut
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ToolRentalOut), request.Id);

        // Same rule as DeleteVehicleRentalOutCommand: only an open loan needs
        // its tool status reverted on delete.
        if (rental.EndDate is null)
        {
            var tool = await _context.Tools
                .FirstOrDefaultAsync(t => t.Id == rental.ToolId, cancellationToken);

            if (tool is not null)
            {
                tool.Status = ToolStatus.Available;
            }
        }

        _context.ToolRentalsOut.Remove(rental);
        await _context.SaveChangesAsync(cancellationToken);
    }
}

public record DeleteAccommodationRateCommand(Guid Id) : IRequest, IRequiresFullFinance;

public class DeleteAccommodationRateCommandHandler : IRequestHandler<DeleteAccommodationRateCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteAccommodationRateCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task Handle(
        DeleteAccommodationRateCommand request,
        CancellationToken cancellationToken)
    {
        if (!CostRules.CanDeleteSpending(_currentUserService.Role))
        {
            throw new ForbiddenAccessException("You may not remove accommodation rates.");
        }

        var rate = await _context.AccommodationRates
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(AccommodationRate), request.Id);

        // Same reopening rule as DeleteVehicleRentalRateCommand: deleting the
        // rate that closed a predecessor must not leave that predecessor
        // stuck ending the day before a rate that no longer exists.
        var predecessor = rate.Kind == AccommodationChargeKind.OneOff
            ? null
            : await _context.AccommodationRates
            .Where(r => r.AccommodationId == rate.AccommodationId
                && r.Kind == rate.Kind
                && r.Id != rate.Id
                && r.EndDate == rate.StartDate.AddDays(-1))
            .FirstOrDefaultAsync(cancellationToken);

        if (predecessor is not null)
        {
            var somethingElseFollows = await _context.AccommodationRates
                .AnyAsync(
                    r => r.AccommodationId == rate.AccommodationId
                        && r.Kind == rate.Kind
                        && r.Id != rate.Id
                        && r.Id != predecessor.Id
                        && r.StartDate > predecessor.EndDate!.Value,
                    cancellationToken);

            if (!somethingElseFollows)
            {
                predecessor.EndDate = null;
            }
        }

        _context.AccommodationRates.Remove(rate);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
