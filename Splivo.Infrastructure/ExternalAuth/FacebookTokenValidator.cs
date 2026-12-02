using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Splivo.Infrastructure.Models;

namespace Splivo.Infrastructure.ExternalAuth
{
    /// <summary>
    /// Validates a Facebook user access token: first confirms with <c>debug_token</c> that it was
    /// issued to OUR app (prevents tokens from other apps being replayed here), then reads the profile.
    /// </summary>
    public sealed class FacebookTokenValidator(
        HttpClient httpClient,
        IOptions<ExternalAuthOptions> options,
        ILogger<FacebookTokenValidator> logger) : IExternalAuthValidator
    {
        private readonly ExternalAuthOptions.FacebookSettings _settings = options.Value.Facebook;

        public LoginProvider Provider => LoginProvider.Facebook;

        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(_settings.AppId) && !string.IsNullOrWhiteSpace(_settings.AppSecret);

        public async Task<ExternalUserInfo?> ValidateAsync(string token, CancellationToken cancellationToken = default)
        {
            var version = _settings.GraphApiVersion;
            var appAccessToken = $"{_settings.AppId}|{_settings.AppSecret}";

            var debugUrl = $"https://graph.facebook.com/{version}/debug_token" +
                           $"?input_token={Uri.EscapeDataString(token)}" +
                           $"&access_token={Uri.EscapeDataString(appAccessToken)}";

            using var debugResponse = await httpClient.GetAsync(debugUrl, cancellationToken);
            if (!debugResponse.IsSuccessStatusCode)
            {
                logger.LogInformation("Facebook debug_token returned {Status}", (int)debugResponse.StatusCode);
                return null;
            }

            var debug = await debugResponse.Content.ReadFromJsonAsync<DebugTokenResponse>(cancellationToken);
            var data = debug?.Data;
            if (data is not { IsValid: true } || data.AppId != _settings.AppId || string.IsNullOrEmpty(data.UserId))
            {
                logger.LogInformation("Facebook token rejected (invalid or issued to another app).");
                return null;
            }

            var meUrl = $"https://graph.facebook.com/{version}/me" +
                        "?fields=id,name,email,picture.width(512).height(512)" +
                        $"&access_token={Uri.EscapeDataString(token)}" +
                        $"&appsecret_proof={ComputeAppSecretProof(token)}";

            using var meResponse = await httpClient.GetAsync(meUrl, cancellationToken);
            if (!meResponse.IsSuccessStatusCode)
            {
                logger.LogInformation("Facebook /me returned {Status}", (int)meResponse.StatusCode);
                return null;
            }

            var me = await meResponse.Content.ReadFromJsonAsync<FacebookUser>(cancellationToken);
            if (me is null || me.Id != data.UserId)
            {
                return null;
            }

            // Facebook only returns an email the user has confirmed with Facebook.
            return new ExternalUserInfo(
                me.Id,
                me.Email,
                EmailVerified: !string.IsNullOrEmpty(me.Email),
                me.Name,
                me.Picture?.Data?.IsSilhouette == true ? null : me.Picture?.Data?.Url);
        }

        private string ComputeAppSecretProof(string accessToken)
        {
            var hash = HMACSHA256.HashData(
                Encoding.UTF8.GetBytes(_settings.AppSecret!), Encoding.UTF8.GetBytes(accessToken));
            return Convert.ToHexStringLower(hash);
        }

        private sealed record DebugTokenResponse([property: JsonPropertyName("data")] DebugTokenData? Data);

        private sealed record DebugTokenData(
            [property: JsonPropertyName("app_id")] string? AppId,
            [property: JsonPropertyName("user_id")] string? UserId,
            [property: JsonPropertyName("is_valid")] bool IsValid);

        private sealed record FacebookUser(
            [property: JsonPropertyName("id")] string Id,
            [property: JsonPropertyName("name")] string? Name,
            [property: JsonPropertyName("email")] string? Email,
            [property: JsonPropertyName("picture")] FacebookPicture? Picture);

        private sealed record FacebookPicture([property: JsonPropertyName("data")] FacebookPictureData? Data);

        private sealed record FacebookPictureData(
            [property: JsonPropertyName("url")] string? Url,
            [property: JsonPropertyName("is_silhouette")] bool IsSilhouette);
    }
}
