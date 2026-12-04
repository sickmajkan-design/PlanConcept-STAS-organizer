using System.Text.Json;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Audit;
using Construction.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Construction.API.Filters;

/// <summary>
/// Writes into the audit trail that a file was taken out: who, which export, and what was asked for. A file that was
/// not served is not recorded.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class RecordsExportAttribute : Attribute, IAsyncActionFilter
{
    private const int FiltersLimit = 2000;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executed = await next();

        if (executed.Exception is not null || executed.Result is not FileResult file)
        {
            return;
        }

        var services = context.HttpContext.RequestServices;
        var db = services.GetRequiredService<IApplicationDbContext>();

        var asked = JsonSerializer.Serialize(
            context.ActionArguments.Where(a => a.Value is not CancellationToken).ToDictionary(a => a.Key, a => a.Value),
            new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
            });

        AuditNote.Add(
            db, services.GetRequiredService<ICurrentUserService>(), services.GetRequiredService<IDateTimeProvider>(),
            AuditAction.Exported, "Export", Guid.Empty,
            ("File", file.FileDownloadName),
            ("From", context.HttpContext.Request.Path.Value),
            ("Asked", asked.Length > FiltersLimit ? asked[..FiltersLimit] : asked));

        // Not the request's cancellation: the file has been produced, so it is written down even if the caller hangs up.
        await db.SaveChangesAsync(CancellationToken.None);
    }
}
