using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Splivo.Infrastructure.Security;
using Splivo.Module.Core.Extensions;
using Splivo.Module.Dtos.Auth;
using Splivo.Module.Dtos.Profile;
using Splivo.Module.Service.Account;
using Splivo.Module.Service.UserList;

namespace Splivo.Module.Core.Controllers.API
{
    /// <summary>The signed-in user's own profile.</summary>
    [ApiController]
    [Authorize]
    [Route("api/users/me")]
    [Produces("application/json")]
    public class UserController(IUserService userService, IAccountService accountService) : ControllerBase
    {
        // Multipart overhead on top of the largest allowed image (AuthOptions.MaxProfilePictureSizeMb max 20).
        private const long MaxUploadRequestBytes = 21 * 1024 * 1024;

        [HttpGet]
        [ProducesResponseType<UserProfileDto>(StatusCodes.Status200OK)]
        public async Task<ActionResult<UserProfileDto>> GetProfile(CancellationToken cancellationToken) =>
            await userService.GetProfileAsync(User.GetUserId(), cancellationToken);

        [HttpPut]
        [ProducesResponseType<UserProfileDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserProfileDto>> UpdateProfile([FromBody] UpdateProfileRequestDto request, CancellationToken cancellationToken) =>
            await userService.UpdateProfileAsync(User.GetUserId(), request, cancellationToken);

        /// <summary>
        /// Change the password (or set one for a social-only account). Signs out every other
        /// device and returns a fresh token pair for this one.
        /// </summary>
        [HttpPut("password")]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        [ProducesResponseType<AuthResponseDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AuthResponseDto>> ChangePassword([FromBody] ChangePasswordRequestDto request, CancellationToken cancellationToken) =>
            await accountService.ChangePasswordAsync(User.GetUserId(), request,
                HttpContext.GetClientContext(request.DeviceName), cancellationToken);

        /// <summary>Upload a profile picture (multipart/form-data, field "file"). JPEG, PNG or WebP.</summary>
        [HttpPut("profile-picture")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(MaxUploadRequestBytes)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxUploadRequestBytes)]
        [ProducesResponseType<UserProfileDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserProfileDto>> UploadProfilePicture(IFormFile file, CancellationToken cancellationToken)
        {
            await using var stream = file.OpenReadStream();
            return await userService.UpdateProfilePictureAsync(User.GetUserId(), stream, file.Length, cancellationToken);
        }

        [HttpDelete("profile-picture")]
        [ProducesResponseType<UserProfileDto>(StatusCodes.Status200OK)]
        public async Task<ActionResult<UserProfileDto>> DeleteProfilePicture(CancellationToken cancellationToken) =>
            await userService.DeleteProfilePictureAsync(User.GetUserId(), cancellationToken);
    }
}
