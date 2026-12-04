using Construction.API.Authorization;
using Construction.Application.Features.Activity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Construction.API.Controllers;

/// <summary>Who did what, who signed in and what was refused. SuperAdmin only.</summary>
[Authorize(Policy = Policies.SuperAdminOnly)]
public class ActivityController : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ActivityDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ActivityDto>> Get([FromQuery] GetActivityQuery query, CancellationToken cancellationToken)
    {
        return Ok(await Mediator.Send(query, cancellationToken));
    }
}
