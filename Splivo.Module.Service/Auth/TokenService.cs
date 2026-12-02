using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Splivo.Infrastructure;
using Splivo.Infrastructure.Exceptions;
using Splivo.Infrastructure.Security;
using Splivo.Module.Data.Models;
using Splivo.Module.Dtos.Auth;
using Splivo.Module.Service.Common;
using Splivo.Module.Service.UserList;

namespace Splivo.Module.Service.Auth
{
    public sealed class TokenService(
        IRepository<RefreshToken> refreshTokens,
        IRepository<UserRole> userRoles,
        IJwtTokenGenerator jwtTokenGenerator,
        UserProfileMapper profileMapper,
        IOptions<JwtOptions> jwtOptions,
        TimeProvider timeProvider,
        ILogger<TokenService> logger) : ITokenService
    {
        private const string InvalidRefreshToken = "Invalid or expired refresh token.";

        public Task<AuthResponseDto> IssueAsync(User user, ClientContext client,
            CancellationToken cancellationToken = default) =>
            CreateSessionAsync(user, client, rotatedFrom: null, cancellationToken);

        public async Task<AuthResponseDto> RefreshAsync(string refreshToken, ClientContext client,
            CancellationToken cancellationToken = default)
        {
            var now = timeProvider.GetUtcNow().UtcDateTime;
            var hash = SecureToken.Hash(refreshToken);

            var stored = await refreshTokens.Query()
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken)
                ?? throw new UnauthorizedException(InvalidRefreshToken);

            if (stored.RevokedOn is not null)
            {
                // A rotated token was presented again: it was probably stolen. End every session.
                if (stored.ReplacedByTokenHash is not null)
                {
                    logger.LogWarning("Refresh token reuse detected for user {UserId}; revoking all sessions.",
                        stored.UserId);
                    await RevokeAllAsync(stored.UserId, cancellationToken);
                }

                throw new UnauthorizedException(InvalidRefreshToken);
            }

            if (stored.ExpiresOn <= now || !stored.User.IsActive)
            {
                throw new UnauthorizedException(InvalidRefreshToken);
            }

            return await CreateSessionAsync(stored.User, client, stored, cancellationToken);
        }

        public async Task RevokeAsync(string refreshToken, CancellationToken cancellationToken = default)
        {
            var now = timeProvider.GetUtcNow().UtcDateTime;
            var hash = SecureToken.Hash(refreshToken);

            var stored = await refreshTokens.Query()
                .FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken);

            if (stored is null || stored.RevokedOn is not null)
            {
                return;
            }

            stored.RevokedOn = now;
            try
            {
                await refreshTokens.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                // Rotated or revoked concurrently; either way it is no longer usable.
            }
        }

        public async Task RevokeAllAsync(long userId, CancellationToken cancellationToken = default)
        {
            var now = timeProvider.GetUtcNow().UtcDateTime;

            await refreshTokens.Query()
                .Where(t => t.UserId == userId && t.RevokedOn == null)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(t => t.RevokedOn, now)
                    .SetProperty(t => t.LatestUpdatedOn, now), cancellationToken);
        }

        private async Task<AuthResponseDto> CreateSessionAsync(User user, ClientContext client,
            RefreshToken? rotatedFrom, CancellationToken cancellationToken)
        {
            var now = timeProvider.GetUtcNow().UtcDateTime;
            var rawRefreshToken = SecureToken.Generate(64);

            var refreshToken = new RefreshToken
            {
                UserId = user.Id,
                TokenHash = SecureToken.Hash(rawRefreshToken),
                ExpiresOn = now.AddDays(jwtOptions.Value.RefreshTokenLifetimeDays),
                CreatedByIp = client.IpAddress,
                DeviceName = client.DeviceName ?? rotatedFrom?.DeviceName
            };

            if (rotatedFrom is not null)
            {
                rotatedFrom.RevokedOn = now;
                rotatedFrom.ReplacedByTokenHash = refreshToken.TokenHash;
            }

            refreshTokens.Add(refreshToken);

            try
            {
                await refreshTokens.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException) when (rotatedFrom is not null)
            {
                // Two requests tried to rotate the same token; only the first one wins.
                throw new UnauthorizedException(InvalidRefreshToken);
            }

            var roles = await userRoles.Query()
                .Where(ur => ur.UserId == user.Id)
                .Select(ur => ur.Role.Name)
                .ToListAsync(cancellationToken);

            var accessToken = jwtTokenGenerator.CreateAccessToken(user.Id, user.Email, user.Name, roles);

            return new AuthResponseDto
            {
                AccessToken = accessToken.Token,
                AccessTokenExpiresAt = accessToken.ExpiresAt,
                RefreshToken = rawRefreshToken,
                RefreshTokenExpiresAt = refreshToken.ExpiresOn,
                User = profileMapper.ToDto(user, roles)
            };
        }
    }
}
