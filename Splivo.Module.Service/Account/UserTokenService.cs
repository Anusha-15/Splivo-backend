using Microsoft.EntityFrameworkCore;
using Splivo.Infrastructure;
using Splivo.Infrastructure.Security;
using Splivo.Module.Data.Models;

namespace Splivo.Module.Service.Account
{
    public sealed class UserTokenService(IRepository<UserToken> userTokens, TimeProvider timeProvider)
        : IUserTokenService
    {
        public async Task<string> CreateAsync(long userId, UserTokenPurpose purpose, TimeSpan lifetime,
            CancellationToken cancellationToken = default)
        {
            var now = timeProvider.GetUtcNow().UtcDateTime;

            // Only the most recent link should work.
            await userTokens.Query()
                .Where(t => t.UserId == userId && t.Purpose == purpose && t.UsedOn == null)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(t => t.UsedOn, now)
                    .SetProperty(t => t.LatestUpdatedOn, now), cancellationToken);

            var rawToken = SecureToken.Generate();
            userTokens.Add(new UserToken
            {
                UserId = userId,
                Purpose = purpose,
                TokenHash = SecureToken.Hash(rawToken),
                ExpiresOn = now.Add(lifetime)
            });
            await userTokens.SaveChangesAsync(cancellationToken);

            return rawToken;
        }

        public async Task<bool> TryConsumeAsync(long userId, UserTokenPurpose purpose, string token,
            CancellationToken cancellationToken = default)
        {
            var now = timeProvider.GetUtcNow().UtcDateTime;
            var hash = SecureToken.Hash(token);

            var stored = await userTokens.Query()
                .FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken);

            if (stored is null || stored.UserId != userId || stored.Purpose != purpose
                || stored.UsedOn is not null || stored.ExpiresOn <= now)
            {
                return false;
            }

            stored.UsedOn = now;
            return true;
        }
    }
}
