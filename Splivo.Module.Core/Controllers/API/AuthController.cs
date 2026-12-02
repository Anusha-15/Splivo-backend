using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Splivo.Infrastructure.Security;
using Splivo.Module.Core.Extensions;
using Splivo.Module.Dtos.Auth;
using Splivo.Module.Dtos.Common;
using Splivo.Module.Dtos.Register;
using Splivo.Module.Service.Account;
using Splivo.Module.Service.Auth;

namespace Splivo.Module.Core.Controllers.API
{
    /// <summary>
    /// Authentication for Web and Mobile clients. Tokens are returned in the response body; send the
    /// access token as "Authorization: Bearer {token}" and call /refresh before it expires.
    /// </summary>
    [ApiController]
    [Route("api/auth")]
    [Produces("application/json")]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    public class AuthController(IAuthService authService, IAccountService accountService) : ControllerBase
    {
        private const string EmailSentIfExists =
            "If an account exists for that email, we've sent a message with further instructions.";

        [AllowAnonymous]
        [HttpPost("register")]
        [ProducesResponseType<RegisterResponseDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request, CancellationToken cancellationToken)
        {
            var result = await authService.RegisterAsync(request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType<AuthResponseDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken) =>
            await authService.LoginAsync(request, HttpContext.GetClientContext(request.DeviceName), cancellationToken);

        /// <summary>Sign in with a Google ID token, Apple identity token or Facebook access token.</summary>
        [AllowAnonymous]
        [HttpPost("social")]
        [ProducesResponseType<AuthResponseDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<AuthResponseDto>> SocialLogin([FromBody] SocialLoginRequestDto request, CancellationToken cancellationToken) =>
            await authService.SocialLoginAsync(request, HttpContext.GetClientContext(request.DeviceName), cancellationToken);

        /// <summary>Exchange a refresh token for a new access/refresh pair. The old refresh token stops working.</summary>
        [AllowAnonymous]
        [HttpPost("refresh")]
        [ProducesResponseType<AuthResponseDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<AuthResponseDto>> Refresh([FromBody] RefreshTokenRequestDto request, CancellationToken cancellationToken) =>
            await authService.RefreshAsync(request, HttpContext.GetClientContext(request.DeviceName), cancellationToken);

        /// <summary>End this session. Works even after the access token has expired.</summary>
        [AllowAnonymous]
        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenRequestDto request, CancellationToken cancellationToken)
        {
            await authService.LogoutAsync(request.RefreshToken, cancellationToken);
            return NoContent();
        }

        /// <summary>End every session of the current user on all devices.</summary>
        [Authorize]
        [HttpPost("logout-all")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> LogoutAll(CancellationToken cancellationToken)
        {
            await authService.LogoutAllAsync(User.GetUserId(), cancellationToken);
            return NoContent();
        }

        [AllowAnonymous]
        [HttpPost("forgot-password")]
        [ProducesResponseType<MessageResponseDto>(StatusCodes.Status200OK)]
        public async Task<ActionResult<MessageResponseDto>> ForgotPassword([FromBody] EmailRequestDto request, CancellationToken cancellationToken)
        {
            await accountService.ForgotPasswordAsync(request.Email, cancellationToken);
            return new MessageResponseDto(EmailSentIfExists);
        }

        [AllowAnonymous]
        [HttpPost("reset-password")]
        [ProducesResponseType<MessageResponseDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MessageResponseDto>> ResetPassword([FromBody] ResetPasswordRequestDto request, CancellationToken cancellationToken)
        {
            await accountService.ResetPasswordAsync(request, cancellationToken);
            return new MessageResponseDto("Your password has been reset. Please sign in with your new password.");
        }

        [AllowAnonymous]
        [HttpPost("verify-email")]
        [ProducesResponseType<MessageResponseDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MessageResponseDto>> VerifyEmail([FromBody] VerifyEmailRequestDto request, CancellationToken cancellationToken)
        {
            await accountService.VerifyEmailAsync(request, cancellationToken);
            return new MessageResponseDto("Your email address has been verified.");
        }

        [AllowAnonymous]
        [HttpPost("resend-verification")]
        [ProducesResponseType<MessageResponseDto>(StatusCodes.Status200OK)]
        public async Task<ActionResult<MessageResponseDto>> ResendVerification([FromBody] EmailRequestDto request, CancellationToken cancellationToken)
        {
            await accountService.ResendEmailVerificationAsync(request.Email, cancellationToken);
            return new MessageResponseDto(EmailSentIfExists);
        }
    }
}
