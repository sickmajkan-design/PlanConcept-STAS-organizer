using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Application.Common.Security;
using Construction.Application.Features.Authentication.Models;
using Construction.Application.Features.Authentication.Services;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.Authentication.Commands.RefreshToken;

public record RefreshTokenCommand : IRequest<AuthResponse>
{
    public string RefreshToken { get; init; } = null!;

    /// <summary>Set by the API layer from the connection, never from the request body.</summary>
    public string? IpAddress { get; init; }
}

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh token is required.");
    }
}

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    private const string InvalidTokenMessage = "Invalid or expired refresh token.";

    /// <summary>
    /// How long after a rotation the old token may still be presented once more. A phone whose reply was lost on a weak
    /// signal sends the old token again; that is a retry, not theft, and must not sign the user out everywhere.
    /// </summary>
    private static readonly TimeSpan RotationGrace = TimeSpan.FromSeconds(30);

    private readonly IApplicationDbContext _context;
    private readonly IAuthTokenService _authTokenService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public RefreshTokenCommandHandler(
        IApplicationDbContext context,
        IAuthTokenService authTokenService,
        IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _authTokenService = authTokenService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = TokenHasher.Sha256(request.RefreshToken);
        var utcNow = _dateTimeProvider.UtcNow;

        var storedToken = await _context.RefreshTokens
            .Include(rt => rt.User)
            .ThenInclude(u => u.Employee)
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);

        if (storedToken is null)
        {
            throw new UnauthorizedException(InvalidTokenMessage);
        }

        var retriedRotation = storedToken.RevokedAt is { } revokedAt
            && storedToken.ReplacedByTokenHash is not null
            && utcNow - revokedAt <= RotationGrace;

        if (storedToken.RevokedAt is not null && !retriedRotation)
        {
            await TreatAsReuseAsync(storedToken.UserId, request.IpAddress, utcNow, cancellationToken);
        }

        if (storedToken.ExpiresAt <= utcNow || !storedToken.User.IsActive)
        {
            throw new UnauthorizedException(InvalidTokenMessage);
        }

        // The token is claimed in one statement ("revoke it where it is still active") BEFORE a new pair is issued, so of
        // any number of requests that present it at the same moment exactly one rotates it. Reading it as active and
        // revoking it later let every one of them through, each with a fresh pair. The clients refresh one request at a
        // time (the panel across tabs too), so a second request with the same token is the same thing as a replay of a
        // rotated one, and gets the same answer.
        // In the grace case the old token is already revoked, so what is claimed is its successor, whose reply never
        // arrived. It is retired in the same way, so still exactly one live token comes out.
        var claimed = await _context.RefreshTokens
            .Where(rt => retriedRotation
                ? rt.TokenHash == storedToken.ReplacedByTokenHash && rt.UserId == storedToken.UserId && rt.RevokedAt == null
                : rt.Id == storedToken.Id && rt.RevokedAt == null)
            .ExecuteUpdateAsync(
                set => set
                    .SetProperty(rt => rt.RevokedAt, utcNow)
                    .SetProperty(rt => rt.RevokedByIp, request.IpAddress),
                cancellationToken);

        if (claimed != 1)
        {
            await TreatAsReuseAsync(storedToken.UserId, request.IpAddress, utcNow, cancellationToken);
        }

        var response = _authTokenService.IssueTokens(storedToken.User, request.IpAddress, out var newToken);

        // Left alone on a retry: the pointer stays at the token that was retired, so a second retry with the same old
        // token finds it revoked and is treated as a replay. One lost reply is forgiven, not an open door.
        if (!retriedRotation)
        {
            storedToken.ReplacedByTokenHash = newToken.TokenHash;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return response;
    }

    /// <summary>
    /// Reuse of a rotated token indicates the token may have been stolen. Revoke every active token for the user to force
    /// a fresh login everywhere, then refuse. Always throws.
    /// </summary>
    private async Task TreatAsReuseAsync(
        Guid userId,
        string? ipAddress,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        await RevokeAllActiveTokensAsync(userId, ipAddress, utcNow, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        throw new UnauthorizedException(InvalidTokenMessage);
    }

    private async Task RevokeAllActiveTokensAsync(
        Guid userId,
        string? ipAddress,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        var activeTokens = await _context.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.RevokedAt == null && rt.ExpiresAt > utcNow)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
        {
            token.RevokedAt = utcNow;
            token.RevokedByIp = ipAddress;
        }
    }
}
