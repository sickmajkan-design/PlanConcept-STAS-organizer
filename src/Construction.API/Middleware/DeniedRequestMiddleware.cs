using System.Text.RegularExpressions;
using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Activity;
using Construction.Domain.Entities;

namespace Construction.API.Middleware;

/// <summary>
/// Records every refusal of a signed-in account: a 403 from a policy or a handler, and a record hidden behind "not found".
/// </summary>
public partial class DeniedRequestMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<DeniedRequestMiddleware> _logger;

    public DeniedRequestMiddleware(RequestDelegate next, IServiceScopeFactory scopes, ILogger<DeniedRequestMiddleware> logger)
    {
        _next = next;
        _scopes = scopes;
        _logger = logger;
    }

    /// <summary>A 403 nothing threw: the endpoint's role policy turned the request away before any handler ran.</summary>
    public const string RoleReason = "The account's role is not allowed to use this part of the system.";

    /// <summary>Never the exception's own text here: it names the record that was hidden.</summary>
    public const string HiddenReason = DeniedBursts.HiddenReason;

    [GeneratedRegex(@"^/?api/(v\{version:apiVersion\}/)?")]
    private static partial Regex ApiPrefix();

    public async Task InvokeAsync(HttpContext context, ICurrentUserService currentUser, IDateTimeProvider clock)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception) when (exception is ForbiddenAccessException or HiddenRecordException)
        {
            await RecordAsync(context, currentUser, clock, exception is HiddenRecordException ? HiddenReason : exception.Message);
            throw;
        }

        if (context.Response.StatusCode == StatusCodes.Status403Forbidden)
        {
            await RecordAsync(context, currentUser, clock, RoleReason);
        }
    }

    private async Task RecordAsync(HttpContext context, ICurrentUserService currentUser, IDateTimeProvider clock, string reason)
    {
        if (currentUser.UserId is not { } userId)
        {
            return;
        }

        var route = (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText ?? "(no route)";
        // Lower-cased: the controller part of a pattern carries the class name's capital.
        route = ApiPrefix().Replace(route, string.Empty).ToLowerInvariant();

        try
        {
            // A scope of its own: the refused handler may have left half-made changes in the request's context.
            using var scope = _scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();

            db.DeniedRequests.Add(new DeniedRequest
            {
                UserId = userId,
                OccurredAt = clock.UtcNow,
                Method = context.Request.Method,
                Route = route.Length > 200 ? route[..200] : route,
                IpAddress = currentUser.IpAddress,
                Reason = reason.Length > 300 ? reason[..300] : reason,
            });

            await db.SaveChangesAsync(CancellationToken.None);
        }
        catch (Exception exception)
        {
            // The refusal itself must reach the caller whatever happens to the record of it.
            _logger.LogError(exception, "Could not record a refused request for {Route}", route);
        }
    }
}
