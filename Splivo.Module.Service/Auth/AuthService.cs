using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Splivo.Infrastructure;
using Splivo.Infrastructure.Exceptions;
using Splivo.Infrastructure.ExternalAuth;
using Splivo.Infrastructure.Models;
using Splivo.Infrastructure.Security;
using Splivo.Module.Data.Models;
using Splivo.Module.Dtos.Auth;
using Splivo.Module.Dtos.Register;
using Splivo.Module.Service.Account;
using Splivo.Module.Service.Common;

namespace Splivo.Module.Service.Auth
{
    public sealed class AuthService(
        IRepository<User> users,
        IRepository<Role> roles,
        IRepository<UserExternalLogin> externalLogins,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IAccountService accountService,
        IEnumerable<IExternalAuthValidator> externalValidators,
        IOptions<AuthOptions> options,
        TimeProvider timeProvider) : IAuthService
    {
        private const string InvalidCredentials = "Invalid email or password.";
        private const int MaxNameLength = 450;
        private const int MaxPictureUrlLength = 2048;

        public async Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var email = EmailNormalizer.Normalize(request.Email);

            // Include soft-deleted users: the unique index on Email still applies to them.
            if (await users.Query().IgnoreQueryFilters().AnyAsync(u => u.Email == email, cancellationToken))
            {
                throw new ConflictException("Email is already registered.");
            }

            var user = new User
            {
                Name = request.Name.Trim(),
                Email = email,
                PasswordHash = passwordHasher.Hash(request.Password),
                IsActive = true,
                IsSocialLogin = false,
                LoginVia = (int)LoginProvider.Email
            };
            await AddDefaultRoleAsync(user, cancellationToken);

            users.Add(user);
            await users.SaveChangesAsync(cancellationToken);

            await accountService.SendEmailVerificationAsync(user, cancellationToken);

            return new RegisterResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                IsActive = user.IsActive,
                EmailConfirmed = user.EmailConfirmed
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, ClientContext client,
            CancellationToken cancellationToken = default)
        {
            var email = EmailNormalizer.Normalize(request.Email);
            var user = await users.Query().FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

            if (user?.PasswordHash is null)
            {
                passwordHasher.SimulateVerify(request.Password);
                throw new UnauthorizedException(InvalidCredentials);
            }

            if (!passwordHasher.Verify(request.Password, user.PasswordHash))
            {
                throw new UnauthorizedException(InvalidCredentials);
            }

            EnsureCanSignIn(user);
            user.LastLoginOn = timeProvider.GetUtcNow().UtcDateTime;

            return await tokenService.IssueAsync(user, client, cancellationToken);
        }

        public async Task<AuthResponseDto> SocialLoginAsync(SocialLoginRequestDto request, ClientContext client,
            CancellationToken cancellationToken = default)
        {
            var provider = (LoginProvider)(int)request.Provider;
            var validator = externalValidators.FirstOrDefault(v => v.Provider == provider);
            if (validator is not { IsConfigured: true })
            {
                throw new BadRequestException($"{provider} sign-in is not enabled.");
            }

            var info = await validator.ValidateAsync(request.Token, cancellationToken)
                       ?? throw new UnauthorizedException($"Invalid or expired {provider} token.");

            var providerName = provider.ToString();
            var user = await externalLogins.Query()
                           .Where(l => l.Provider == providerName && l.ProviderKey == info.ProviderKey)
                           .Select(l => l.User)
                           .FirstOrDefaultAsync(cancellationToken)
                       ?? await LinkOrCreateUserAsync(provider, info, request.Name, cancellationToken);

            EnsureCanSignIn(user);
            user.LastLoginOn = timeProvider.GetUtcNow().UtcDateTime;

            return await tokenService.IssueAsync(user, client, cancellationToken);
        }

        public Task<AuthResponseDto> RefreshAsync(RefreshTokenRequestDto request, ClientContext client,
            CancellationToken cancellationToken = default) =>
            tokenService.RefreshAsync(request.RefreshToken, client, cancellationToken);

        public Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default) =>
            tokenService.RevokeAsync(refreshToken, cancellationToken);

        public Task LogoutAllAsync(long userId, CancellationToken cancellationToken = default) =>
            tokenService.RevokeAllAsync(userId, cancellationToken);

        private async Task<User> LinkOrCreateUserAsync(LoginProvider provider, ExternalUserInfo info,
            string? requestedName, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(info.Email))
            {
                throw new BadRequestException(
                    $"{provider} did not share an email address. Please allow email access and try again.");
            }

            var email = EmailNormalizer.Normalize(info.Email);
            var existing = await users.Query().IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

            if (existing is not null)
            {
                if (existing.IsDeleted)
                {
                    throw new ForbiddenException("This account is no longer available.");
                }

                // Only link when the provider vouches for the email; otherwise anyone could create a
                // social account with someone else's address and take over their Splivo account.
                if (!info.EmailVerified)
                {
                    throw new ConflictException(
                        "An account with this email already exists. Sign in with your password to continue.");
                }

                existing.EmailConfirmed = true;
                if (existing.ProfilePictureKey is null && existing.ProfilePictureUrl is null)
                {
                    existing.ProfilePictureUrl = SafePictureUrl(info.PictureUrl);
                }

                externalLogins.Add(new UserExternalLogin
                {
                    UserId = existing.Id,
                    Provider = provider.ToString(),
                    ProviderKey = info.ProviderKey
                });
                await users.SaveChangesAsync(cancellationToken);
                return existing;
            }

            var name = new[] { info.Name, requestedName, email.Split('@')[0] }
                .First(n => !string.IsNullOrWhiteSpace(n))!.Trim();

            var user = new User
            {
                Name = name.Length > MaxNameLength ? name[..MaxNameLength] : name,
                Email = email,
                EmailConfirmed = info.EmailVerified,
                IsActive = true,
                IsSocialLogin = true,
                SocialLoginApp = provider.ToString(),
                LoginVia = (int)provider,
                ProfilePictureUrl = SafePictureUrl(info.PictureUrl)
            };
            user.ExternalLogins.Add(new UserExternalLogin
            {
                Provider = provider.ToString(),
                ProviderKey = info.ProviderKey
            });
            await AddDefaultRoleAsync(user, cancellationToken);

            users.Add(user);
            await users.SaveChangesAsync(cancellationToken);

            if (!user.EmailConfirmed)
            {
                await accountService.SendEmailVerificationAsync(user, cancellationToken);
            }

            return user;
        }

        private void EnsureCanSignIn(User user)
        {
            if (!user.IsActive)
            {
                throw new ForbiddenException("This account has been disabled.");
            }

            if (options.Value.RequireConfirmedEmail && !user.EmailConfirmed)
            {
                throw new ForbiddenException("Please verify your email address before signing in.");
            }
        }

        private async Task AddDefaultRoleAsync(User user, CancellationToken cancellationToken)
        {
            var roleId = await roles.Query()
                .Where(r => r.Name == RoleNames.User)
                .Select(r => (long?)r.Id)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new InvalidOperationException(
                    $"Default role '{RoleNames.User}' is missing. Apply the database migrations.");

            user.UserRoles.Add(new UserRole { RoleId = roleId });
        }

        private static string? SafePictureUrl(string? url) =>
            url is { Length: <= MaxPictureUrlLength } && url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                ? url
                : null;
    }
}
