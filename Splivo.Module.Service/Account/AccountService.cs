using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Splivo.Infrastructure;
using Splivo.Infrastructure.Exceptions;
using Splivo.Infrastructure.Security;
using Splivo.Module.Data.Models;
using Splivo.Module.Dtos.Auth;
using Splivo.Module.Dtos.Profile;
using Splivo.Module.Service.Auth;
using Splivo.Module.Service.Common;
using Splivo.Module.Service.Emails;

namespace Splivo.Module.Service.Account
{
    public sealed class AccountService(
        IRepository<User> users,
        IUserTokenService userTokens,
        ITokenService tokenService,
        IAccountEmailService accountEmails,
        IPasswordHasher passwordHasher,
        IOptions<AuthOptions> options) : IAccountService
    {
        private const string InvalidLink = "This link is invalid or has expired. Please request a new one.";

        private readonly AuthOptions _options = options.Value;

        private TimeSpan VerificationLifetime => TimeSpan.FromHours(_options.EmailVerificationTokenLifetimeHours);
        private TimeSpan ResetLifetime => TimeSpan.FromMinutes(_options.PasswordResetTokenLifetimeMinutes);

        public async Task SendEmailVerificationAsync(User user, CancellationToken cancellationToken = default)
        {
            var token = await userTokens.CreateAsync(user.Id, UserTokenPurpose.EmailVerification,
                VerificationLifetime, cancellationToken);
            await accountEmails.SendEmailVerificationAsync(user, token, VerificationLifetime, cancellationToken);
        }

        public async Task ResendEmailVerificationAsync(string email, CancellationToken cancellationToken = default)
        {
            var user = await FindActiveUserAsync(email, cancellationToken);
            if (user is { EmailConfirmed: false })
            {
                await SendEmailVerificationAsync(user, cancellationToken);
            }
        }

        public async Task VerifyEmailAsync(VerifyEmailRequestDto request, CancellationToken cancellationToken = default)
        {
            var user = await FindActiveUserAsync(request.Email, cancellationToken)
                       ?? throw new BadRequestException(InvalidLink);

            if (user.EmailConfirmed)
            {
                return; // Link clicked twice: nothing to do.
            }

            if (!await userTokens.TryConsumeAsync(user.Id, UserTokenPurpose.EmailVerification, request.Token,
                    cancellationToken))
            {
                throw new BadRequestException(InvalidLink);
            }

            user.EmailConfirmed = true;
            await users.SaveChangesAsync(cancellationToken);
        }

        public async Task ForgotPasswordAsync(string email, CancellationToken cancellationToken = default)
        {
            var user = await FindActiveUserAsync(email, cancellationToken);
            if (user is null)
            {
                return;
            }

            var token = await userTokens.CreateAsync(user.Id, UserTokenPurpose.PasswordReset, ResetLifetime,
                cancellationToken);
            await accountEmails.SendPasswordResetAsync(user, token, ResetLifetime, cancellationToken);
        }

        public async Task ResetPasswordAsync(ResetPasswordRequestDto request, CancellationToken cancellationToken = default)
        {
            var user = await FindActiveUserAsync(request.Email, cancellationToken)
                       ?? throw new BadRequestException(InvalidLink);

            if (!await userTokens.TryConsumeAsync(user.Id, UserTokenPurpose.PasswordReset, request.Token,
                    cancellationToken))
            {
                throw new BadRequestException(InvalidLink);
            }

            user.PasswordHash = passwordHasher.Hash(request.NewPassword);
            user.EmailConfirmed = true; // The user just proved they control the inbox.
            await users.SaveChangesAsync(cancellationToken);

            await tokenService.RevokeAllAsync(user.Id, cancellationToken);
        }

        public async Task<AuthResponseDto> ChangePasswordAsync(long userId, ChangePasswordRequestDto request,
            ClientContext client, CancellationToken cancellationToken = default)
        {
            var user = await users.Query().FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
                       ?? throw new NotFoundException("User not found.");

            if (user.PasswordHash is not null
                && (string.IsNullOrEmpty(request.CurrentPassword)
                    || !passwordHasher.Verify(request.CurrentPassword, user.PasswordHash)))
            {
                throw new BadRequestException("Current password is incorrect.");
            }

            user.PasswordHash = passwordHasher.Hash(request.NewPassword);

            await tokenService.RevokeAllAsync(user.Id, cancellationToken);
            return await tokenService.IssueAsync(user, client, cancellationToken);
        }

        private Task<User?> FindActiveUserAsync(string email, CancellationToken cancellationToken)
        {
            var normalized = EmailNormalizer.Normalize(email);
            return users.Query().FirstOrDefaultAsync(u => u.Email == normalized && u.IsActive, cancellationToken);
        }
    }
}
