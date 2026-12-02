using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Splivo.Infrastructure;
using Splivo.Infrastructure.Exceptions;
using Splivo.Infrastructure.Storage;
using Splivo.Module.Data.Models;
using Splivo.Module.Dtos.Profile;
using Splivo.Module.Service.Auth;
using Splivo.Module.Service.Common;

namespace Splivo.Module.Service.UserList
{
    public class UserService(
        IRepository<User> userRepository,
        IFileStorage fileStorage,
        UserProfileMapper profileMapper,
        IOptions<AuthOptions> options) : IUserService
    {
        private const string ProfilePictureFolder = "avatars";

        public async Task<UserProfileDto> GetProfileAsync(long userId, CancellationToken cancellationToken = default)
        {
            var user = await GetUserAsync(userId, cancellationToken);
            return ToDto(user);
        }

        public async Task<UserProfileDto> UpdateProfileAsync(long userId, UpdateProfileRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var user = await GetUserAsync(userId, cancellationToken);

            user.Name = request.Name.Trim();
            user.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();
            await userRepository.SaveChangesAsync(cancellationToken);

            return ToDto(user);
        }

        public async Task<UserProfileDto> UpdateProfilePictureAsync(long userId, Stream content, long length,
            CancellationToken cancellationToken = default)
        {
            var maxBytes = options.Value.MaxProfilePictureSizeMb * 1024L * 1024L;
            if (length <= 0)
                throw new BadRequestException("The uploaded file is empty.");
            if (length > maxBytes)
                throw new BadRequestException($"The image must be {options.Value.MaxProfilePictureSizeMb} MB or smaller.");

            using var buffer = new MemoryStream((int)length);
            await content.CopyToAsync(buffer, cancellationToken);
            if (buffer.Length > maxBytes)
                throw new BadRequestException($"The image must be {options.Value.MaxProfilePictureSizeMb} MB or smaller.");

            var header = buffer.GetBuffer().AsSpan(0, (int)Math.Min(ImageFormatDetector.HeaderLength, buffer.Length));
            var extension = ImageFormatDetector.DetectExtension(header)
                            ?? throw new BadRequestException("Only JPEG, PNG and WebP images are allowed.");

            var user = await GetUserAsync(userId, cancellationToken);
            var previousKey = user.ProfilePictureKey;

            buffer.Position = 0;
            var newKey = await fileStorage.SaveAsync(buffer, ProfilePictureFolder, extension, cancellationToken);

            user.ProfilePictureKey = newKey;
            try
            {
                await userRepository.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                await fileStorage.DeleteAsync(newKey, CancellationToken.None);
                throw;
            }

            if (previousKey is not null)
            {
                await fileStorage.DeleteAsync(previousKey, CancellationToken.None);
            }

            return ToDto(user);
        }

        public async Task<UserProfileDto> DeleteProfilePictureAsync(long userId,
            CancellationToken cancellationToken = default)
        {
            var user = await GetUserAsync(userId, cancellationToken);
            var previousKey = user.ProfilePictureKey;

            user.ProfilePictureKey = null;
            user.ProfilePictureUrl = null;
            await userRepository.SaveChangesAsync(cancellationToken);

            if (previousKey is not null)
            {
                await fileStorage.DeleteAsync(previousKey, CancellationToken.None);
            }

            return ToDto(user);
        }

        private async Task<User> GetUserAsync(long userId, CancellationToken cancellationToken) =>
            await userRepository.Query()
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        private UserProfileDto ToDto(User user) =>
            profileMapper.ToDto(user, user.UserRoles.Select(ur => ur.Role.Name));
    }
}
