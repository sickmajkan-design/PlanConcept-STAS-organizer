using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Common.Security;

/// <summary>
/// Who may administer whom.
///
/// <para>
/// Role-based policies on the controller decide who reaches the user-management
/// endpoints at all. They cannot express the rule that matters once inside:
/// an administrator must not be able to grant access they do not themselves
/// hold, or take it away from someone senior to them. Without this, any Admin
/// could mint a second Admin — or a Super Admin — and privilege escalation is
/// one request away.
/// </para>
///
/// <para>
/// <see cref="UserRole"/> is ordered by seniority (SuperAdmin = 1 … Worker = 5),
/// so the numeric value is the rank and a smaller value outranks a larger one.
/// </para>
/// </summary>
public static class RoleAdministration
{
    /// <summary>
    /// Whether <paramref name="caller"/> may act on an account holding
    /// <paramref name="target"/>.
    ///
    /// <para>
    /// Everyone may act strictly below themselves. A Super Admin is the
    /// exception and may act on peers, because otherwise a compromised or
    /// departing Super Admin could never be removed by anyone.
    /// </para>
    /// </summary>
    public static bool CanManage(UserRole caller, UserRole target) =>
        caller == UserRole.SuperAdmin || (int)caller < (int)target;

    /// <summary>
    /// Whether <paramref name="caller"/> may grant <paramref name="role"/>.
    /// Same rule as <see cref="CanManage"/>: granting a role you could not
    /// then administer would hand out access you do not hold.
    /// </summary>
    public static bool CanAssign(UserRole caller, UserRole role) => CanManage(caller, role);

    /// <summary>Throws unless the caller outranks the target account.</summary>
    public static void EnsureCanManage(UserRole caller, UserRole target)
    {
        if (!CanManage(caller, target))
        {
            throw new ForbiddenAccessException(
                $"A {caller} may not administer a {target} account.");
        }
    }

    /// <summary>Throws unless the caller may hand out the role.</summary>
    public static void EnsureCanAssign(UserRole caller, UserRole role)
    {
        if (!CanAssign(caller, role))
        {
            throw new ForbiddenAccessException(
                $"A {caller} may not grant the {role} role.");
        }
    }

    /// <summary>
    /// Refuses to hand the caller an account that sees more than they do: whoever sets its password or e-mail
    /// signs in as it, and reads what was never granted to them.
    /// </summary>
    public static async Task EnsureSeesNoMoreAsync(
        IApplicationDbContext context, ICurrentUserService caller, User target, CancellationToken cancellationToken)
    {
        // Nothing granted on the target is nothing to take.
        if (caller.Role == UserRole.SuperAdmin
            || target is { FinanceAccess: FinanceAccess.None, BookAccess: false, CanViewCustomerTaxDetails: false })
        {
            return;
        }

        var own = await context.Users.AsNoTracking()
            .Where(u => u.Id == caller.UserId)
            .Select(u => new { u.FinanceAccess, u.BookAccess, u.CanViewCustomerTaxDetails })
            .FirstOrDefaultAsync(cancellationToken);

        if (own is null
            || target.FinanceAccess > own.FinanceAccess
            || (target.BookAccess && !own.BookAccess)
            || (target.CanViewCustomerTaxDetails && !own.CanViewCustomerTaxDetails))
        {
            throw new ForbiddenAccessException(
                "Only a Super Admin may change the sign-in of an account that sees more than yours.");
        }
    }
}
