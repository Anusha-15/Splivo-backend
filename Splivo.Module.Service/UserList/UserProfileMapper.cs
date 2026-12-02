using Splivo.Infrastructure.Models;
using Splivo.Infrastructure.Storage;
using Splivo.Module.Data.Models;
using Splivo.Module.Dtos.Profile;

namespace Splivo.Module.Service.UserList
{
    /// <summary>Single place that turns a <see cref="User"/> into the profile returned to clients.</summary>
    public sealed class UserProfileMapper(IFileStorage fileStorage)
    {
        public UserProfileDto ToDto(User user, IEnumerable<string> roles) => new()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            EmailConfirmed = user.EmailConfirmed,
            PhoneNumber = user.PhoneNumber,
            ProfilePictureUrl = user.ProfilePictureKey is not null
                ? fileStorage.GetPublicUrl(user.ProfilePictureKey)
                : user.ProfilePictureUrl,
            HasPassword = user.PasswordHash is not null,
            LoginProvider = Enum.IsDefined(typeof(LoginProvider), user.LoginVia)
                ? ((LoginProvider)user.LoginVia).ToString()
                : LoginProvider.Email.ToString(),
            Roles = roles.ToList(),
            CreatedOn = user.CreatedOn
        };
    }
}
