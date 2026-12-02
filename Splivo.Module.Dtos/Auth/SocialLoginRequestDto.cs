using System.ComponentModel.DataAnnotations;

namespace Splivo.Module.Dtos.Auth
{
    public enum SocialLoginProvider
    {
        Google = 1,
        Apple = 2,
        Facebook = 3
    }

    public class SocialLoginRequestDto
    {
        [Required]
        [EnumDataType(typeof(SocialLoginProvider))]
        public SocialLoginProvider Provider { get; set; }

        /// <summary>
        /// Google: ID token. Apple: identity token. Facebook: user access token.
        /// Obtained by the Web/Mobile client from the provider SDK.
        /// </summary>
        [Required(ErrorMessage = "Token is required.")]
        [StringLength(8192)]
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// Display name. Only used when creating a new account and the provider does not
        /// supply one (Apple sends the name to the client on first sign-in only).
        /// </summary>
        [StringLength(450)]
        public string? Name { get; set; }

        [StringLength(200)]
        public string? DeviceName { get; set; }
    }
}
