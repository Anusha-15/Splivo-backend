using Splivo.Module.Dtos.Profile;

namespace Splivo.Module.Service.UserList
{
    public interface IUserService
    {
        Task<UserProfileDto> GetProfileAsync(long userId, CancellationToken cancellationToken = default);

        Task<UserProfileDto> UpdateProfileAsync(long userId, UpdateProfileRequestDto request,
            CancellationToken cancellationToken = default);

        /// <summary>Replaces the profile picture. Accepts JPEG, PNG or WebP.</summary>
        Task<UserProfileDto> UpdateProfilePictureAsync(long userId, Stream content, long length,
            CancellationToken cancellationToken = default);

        Task<UserProfileDto> DeleteProfilePictureAsync(long userId, CancellationToken cancellationToken = default);
    }
}
