using Construction.Application.Features.Authentication.Commands.ChangePassword;
using Construction.Application.Features.Authentication.Commands.ForgotPassword;
using Construction.Application.Features.Authentication.Commands.Login;
using Construction.Application.Features.Authentication.Commands.Logout;
using Construction.Application.Features.Authentication.Commands.Mfa;
using Construction.Application.Features.Authentication.Commands.VerifyMfa;
using Construction.API.Authorization;
using Construction.Application.Features.Authentication.Commands.RefreshToken;
using Construction.Application.Features.Authentication.Commands.ResetPassword;
using Construction.Application.Features.Authentication.Commands.UpdatePreferredLanguage;
using Construction.Application.Features.Authentication.Models;
using Construction.Application.Features.Authentication.Queries.GetCurrentUser;
using Construction.Application.Features.Privacy.Commands.RequestAccountDeletion;
using Construction.API.Authentication;
using Construction.API.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Construction.API.Controllers;

public class AuthController : ApiControllerBase
{
    private RefreshTokenCookie Cookie =>
        HttpContext.RequestServices.GetRequiredService<RefreshTokenCookie>();

    /// <summary>Authenticates a user and returns an access/refresh token pair.</summary>
    [HttpPost("login")]
    [EnableRateLimiting(RateLimitingExtensions.CredentialsPolicy)]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login(
        LoginCommand command,
        CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(command with { IpAddress = ClientIpAddress, UserAgent = Request.Headers.UserAgent.ToString() }, cancellationToken);

        return Ok(IssueCookieIfAsked(response));
    }

    /// <summary>Second step of a sign-in for an account with an authenticator: the challenge and a code.</summary>
    [HttpPost("mfa/verify")]
    [EnableRateLimiting(RateLimitingExtensions.CredentialsPolicy)]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> VerifyMfa(
        VerifyMfaCommand command,
        CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(
            command with { IpAddress = ClientIpAddress, UserAgent = Request.Headers.UserAgent.ToString() },
            cancellationToken);

        return Ok(IssueCookieIfAsked(response));
    }

    /// <summary>Whether this server can hold a second factor at all, and whether the caller's role is expected to use one.</summary>
    [HttpGet("mfa")]
    [Authorize(Policy = Policies.AllEmployees)]
    [ProducesResponseType(typeof(MfaStatusDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<MfaStatusDto>> MfaStatus(CancellationToken cancellationToken) =>
        Ok(await Mediator.Send(new GetMfaStatusQuery(), cancellationToken));

    /// <summary>Starts setting up an authenticator for the signed-in account.</summary>
    [HttpPost("mfa/setup")]
    [EnableRateLimiting(RateLimitingExtensions.CredentialsPolicy)]
    [Authorize(Policy = Policies.AllEmployees)]
    [ProducesResponseType(typeof(MfaSetupDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MfaSetupDto>> BeginMfaSetup(CancellationToken cancellationToken) =>
        Ok(await Mediator.Send(new BeginMfaSetupCommand(), cancellationToken));

    /// <summary>Confirms the authenticator with a first code and returns the recovery codes, once.</summary>
    [HttpPost("mfa/enable")]
    [EnableRateLimiting(RateLimitingExtensions.CredentialsPolicy)]
    [Authorize(Policy = Policies.AllEmployees)]
    [ProducesResponseType(typeof(MfaEnabledDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<MfaEnabledDto>> EnableMfa(
        EnableMfaCommand command,
        CancellationToken cancellationToken) =>
        Ok(await Mediator.Send(command, cancellationToken));

    /// <summary>Switches the authenticator off; needs the password and a current code.</summary>
    [HttpPost("mfa/disable")]
    [EnableRateLimiting(RateLimitingExtensions.CredentialsPolicy)]
    [Authorize(Policy = Policies.AllEmployees)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DisableMfa(
        DisableMfaCommand command,
        CancellationToken cancellationToken)
    {
        await Mediator.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>Rotates the refresh token and returns a fresh token pair.</summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Refresh(
        TokenRequest? request,
        CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(
            new RefreshTokenCommand
            {
                // A browser sends nothing in the body; the token it holds is
                // in a cookie it cannot read.
                RefreshToken = Cookie.Read(HttpContext, request?.RefreshToken)!,
                IpAddress = ClientIpAddress,
            },
            cancellationToken);

        // A token that came from the cookie goes back into the cookie, header or not: otherwise a script on the
        // page could call this without the header and read the new token out of the answer.
        return Ok(string.IsNullOrWhiteSpace(request?.RefreshToken)
            ? Cookie.Issue(HttpContext, response)
            : IssueCookieIfAsked(response));
    }

    /// <summary>Revokes the presented refresh token, ending the session.</summary>
    /// <remarks>
    /// Anonymous, like refresh: holding the refresh token is the proof, and the
    /// handler already refuses to let a signed-in user revoke somebody else's.
    /// Requiring a live access token as well meant the admin panel could not
    /// sign out a session it was ending for inactivity — the access token lasts
    /// fifteen minutes and the idle limit is thirty, so by then it is always
    /// dead, the call answered 401, and the refresh cookie stayed behind for
    /// the next tab to quietly sign straight back in with.
    /// </remarks>
    [HttpPost("logout")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(
        TokenRequest? request,
        CancellationToken cancellationToken)
    {
        var refreshToken = Cookie.Read(HttpContext, request?.RefreshToken);

        // Nothing to revoke — a signed-out browser, an expired cookie — is not a bad request:
        // the panel calls this unconditionally so that no cookie is ever left behind, and
        // answering 400 to it put an error in every visitor's console.
        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            await Mediator.Send(
                new LogoutCommand
                {
                    RefreshToken = refreshToken,
                    IpAddress = ClientIpAddress,
                },
                cancellationToken);
        }

        // Unconditionally, not only in cookie mode: signing out has to leave
        // nothing behind, and a client that switched modes mid-session would
        // otherwise keep a cookie nobody clears.
        Cookie.Clear(HttpContext);

        return NoContent();
    }

    /// <summary>Changes the current user's password and revokes all sessions.</summary>
    [HttpPost("change-password")]
    [EnableRateLimiting(RateLimitingExtensions.CredentialsPolicy)]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordCommand command,
        CancellationToken cancellationToken)
    {
        await Mediator.Send(command, cancellationToken);

        // Every session is revoked by the command, so the cookie now carries a
        // token the API will refuse. Leaving it would mean the browser keeps
        // presenting a dead credential until it expires.
        Cookie.Clear(HttpContext);

        return NoContent();
    }

    /// <summary>
    /// Starts the password-reset flow. Always returns 202 regardless of whether
    /// the email exists, to prevent account enumeration.
    /// </summary>
    [HttpPost("forgot-password")]
    [EnableRateLimiting(RateLimitingExtensions.CredentialsPolicy)]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ForgotPassword(
        ForgotPasswordCommand command,
        CancellationToken cancellationToken)
    {
        await Mediator.Send(command, cancellationToken);
        return Accepted();
    }

    /// <summary>Completes the password-reset flow using the emailed token.</summary>
    [HttpPost("reset-password")]
    [EnableRateLimiting(RateLimitingExtensions.CredentialsPolicy)]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordCommand command,
        CancellationToken cancellationToken)
    {
        await Mediator.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Moves the refresh token into a cookie when the caller asked for one.
    /// </summary>
    private AuthResponse IssueCookieIfAsked(AuthResponse response) =>
        RefreshTokenCookie.WantsCookie(HttpContext)
            ? Cookie.Issue(HttpContext, response)
            : response;

    /// <summary>Returns the authenticated user's profile.</summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserDto>> Me(CancellationToken cancellationToken)
    {
        var user = await Mediator.Send(new GetCurrentUserQuery(), cancellationToken);
        return Ok(user);
    }

    /// <summary>
    /// Records which language the current user reads the app in, so a push
    /// notification sent before the app is opened can be rendered in it too.
    /// </summary>
    [HttpPut("me/language")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateMyLanguage(
        UpdatePreferredLanguageCommand command,
        CancellationToken cancellationToken)
    {
        await Mediator.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>The current user asks for their personal data to be erased; the Super Admins are told.</summary>
    [HttpPost("me/deletion-request")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RequestMyDeletion(CancellationToken cancellationToken)
    {
        await Mediator.Send(new RequestAccountDeletionCommand(), cancellationToken);
        return NoContent();
    }
}
