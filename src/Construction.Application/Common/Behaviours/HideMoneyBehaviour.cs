using Construction.Application.Common.Interfaces;
using Construction.Application.Common.Models;
using Construction.Application.Features.Finance;
using Construction.Application.Features.Tools.Models;
using Construction.Application.Features.Vehicles.Models;
using Construction.Domain.Enums;
using MediatR;

namespace Construction.Application.Common.Behaviours;

/// <summary>A record everybody may read that carries amounts not everybody may.</summary>
public interface IHidesMoney
{
    /// <param name="seesSpending">The finance right (<see cref="FinanceRules.CanSeeSpendingAsync"/>).</param>
    /// <param name="seesFines">Fines are the office's (Admin and above), as their own endpoint is.</param>
    void HideMoney(bool seesSpending, bool seesFines);
}

/// <summary>
/// Blanks those amounts on the way out, in one place for every query and command that returns such a record
/// (lists, one record, the QR lookup, check-out and return).
/// </summary>
public class HideMoneyBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public HideMoneyBehaviour(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var response = await next();

        IEnumerable<IHidesMoney>? records = response switch
        {
            IHidesMoney one => [one],
            IEnumerable<IHidesMoney> many => many,
            PagedList<VehicleDto> page => page.Items,
            PagedList<ToolDto> page => page.Items,
            _ => null
        };

        if (records is not null)
        {
            var spending = await FinanceRules.CanSeeSpendingAsync(_context, _currentUser, cancellationToken);
            var fines = _currentUser.Role is UserRole.SuperAdmin or UserRole.Admin;

            foreach (var record in records)
            {
                record.HideMoney(spending, fines);
            }
        }

        return response;
    }
}
