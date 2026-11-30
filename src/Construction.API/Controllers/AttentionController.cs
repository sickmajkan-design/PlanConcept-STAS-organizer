using Construction.API.Authorization;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Attention;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Construction.API.Controllers;

/// <summary>What is waiting for the caller to act on, limited to what their role may act on.</summary>
[Authorize(Policy = Policies.AllEmployees)]
public class AttentionController : ApiControllerBase
{
    /// <summary>
    /// The answer is about two dozen small queries and the panel asks for it on every screen, so it is kept
    /// briefly. Short enough that a request that was just answered shows up as gone within the half minute.
    /// </summary>
    private static readonly TimeSpan Keep = TimeSpan.FromSeconds(30);

    private readonly IMemoryCache _cache;
    private readonly ICurrentUserService _currentUser;

    public AttentionController(IMemoryCache cache, ICurrentUserService currentUser)
    {
        _cache = cache;
        _currentUser = currentUser;
    }

    [HttpGet("/api/v{version:apiVersion}/attention")]
    [HttpGet("/api/attention")]
    [ProducesResponseType(typeof(AttentionDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AttentionDto>> Get([FromQuery] GetAttentionQuery query, CancellationToken cancellationToken)
    {
        // Per person, not per role: what a user may see can depend on a grant of their own (the book of money).
        var key = $"attention:{_currentUser.UserId}:{query.BranchId}:{query.Basis}";

        var result = await _cache.GetOrCreateAsync(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = Keep;
            return Mediator.Send(query, cancellationToken);
        });

        return Ok(result);
    }
}
