using Construction.API.Authorization;
using Construction.Application.Features.SiteDiary;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Construction.API.Controllers;

/// <summary>The diaries of all the sites the caller may see, side by side.</summary>
[Authorize(Policy = Policies.ForemanAndAbove)]
[Route("api/v{version:apiVersion}/diary")]
[Route("api/diary")]
public class SiteDiaryOverviewController : ApiControllerBase
{
    [HttpGet("overview")]
    [ProducesResponseType(typeof(DiaryOverviewDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DiaryOverviewDto>> GetOverview(
        [FromQuery] GetDiaryOverviewQuery query, CancellationToken cancellationToken)
    {
        return Ok(await Mediator.Send(query, cancellationToken));
    }
}
