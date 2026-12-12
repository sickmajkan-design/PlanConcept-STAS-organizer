using Construction.API.Authorization;
using Construction.API.Filters;
using Construction.Application.Features.SiteDiary;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Construction.API.Controllers;

/// <summary>The company's work diary: one entry per site and day.</summary>
[Authorize(Policy = Policies.ForemanAndAbove)]
[Route("api/v{version:apiVersion}/projects/{projectId:guid}/diary")]
[Route("api/projects/{projectId:guid}/diary")]
public class SiteDiaryController : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<DiaryMonthDayDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DiaryMonthDayDto>>> GetMonth(
        Guid projectId, [FromQuery] int year, [FromQuery] int month, CancellationToken cancellationToken)
    {
        return Ok(await Mediator.Send(new GetDiaryMonthQuery(projectId, year, month), cancellationToken));
    }

    [HttpGet("{date}")]
    [ProducesResponseType(typeof(DiaryDayDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DiaryDayDto>> GetDay(Guid projectId, DateOnly date, CancellationToken cancellationToken)
    {
        return Ok(await Mediator.Send(new GetDiaryDayQuery(projectId, date), cancellationToken));
    }

    [HttpPut("{date}")]
    [Idempotent]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Save(
        Guid projectId, DateOnly date, [FromBody] SaveDiaryDayCommand command, CancellationToken cancellationToken)
    {
        await Mediator.Send(command with { ProjectId = projectId, Date = date }, cancellationToken);
        return NoContent();
    }

    [HttpPost("{date}/lock")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Lock(Guid projectId, DateOnly date, CancellationToken cancellationToken)
    {
        await Mediator.Send(new LockDiaryDayCommand(projectId, date), cancellationToken);
        return NoContent();
    }

    [HttpPost("{date}/unlock")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Unlock(
        Guid projectId, DateOnly date, [FromBody] UnlockDiaryRequest request, CancellationToken cancellationToken)
    {
        await Mediator.Send(new UnlockDiaryDayCommand(projectId, date, request.Reason), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{date}")]
    [Authorize(Policy = Policies.AdminAndAbove)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid projectId, DateOnly date, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteDiaryDayCommand(projectId, date), cancellationToken);
        return NoContent();
    }

    [HttpPost("{date}/photos")]
    [RequestSizeLimit(30 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 30 * 1024 * 1024)]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Guid>> AddPhoto(
        Guid projectId, DateOnly date, [FromForm] AddDiaryPhotoRequest request, CancellationToken cancellationToken)
    {
        if (request.File is null)
        {
            ModelState.AddModelError(nameof(request.File), "A file is required.");
            return ValidationProblem(ModelState);
        }

        await using var stream = request.File.OpenReadStream();

        return Ok(await Mediator.Send(
            new AddDiaryPhotoCommand
            {
                ProjectId = projectId,
                Date = date,
                ClientId = request.ClientId,
                FileName = request.File.FileName,
                SizeBytes = request.File.Length,
                Content = stream,
                TakenAt = request.TakenAt?.UtcDateTime,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Caption = request.Caption,
            },
            cancellationToken));
    }

    [HttpGet("{date}/photos/{photoId:guid}/content")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPhoto(Guid projectId, DateOnly date, Guid photoId, CancellationToken cancellationToken)
    {
        var file = await Mediator.Send(new GetDiaryPhotoQuery(projectId, date, photoId), cancellationToken);

        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpDelete("{date}/photos/{photoId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeletePhoto(
        Guid projectId, DateOnly date, Guid photoId, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteDiaryPhotoCommand(projectId, date, photoId), cancellationToken);
        return NoContent();
    }
}

public class UnlockDiaryRequest
{
    public string? Reason { get; set; }
}

public class AddDiaryPhotoRequest
{
    public Guid ClientId { get; set; }

    public IFormFile? File { get; set; }

    public DateTimeOffset? TakenAt { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public string? Caption { get; set; }
}
