using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Splivo.Infrastructure.Email;
using Splivo.Infrastructure.ExternalAuth;
using Splivo.Infrastructure.Modules;
using Splivo.Infrastructure.Security;
using Splivo.Infrastructure.Storage;
using Splivo.Infrastructure.Web;

namespace Splivo.Infrastructure
{
    /// <summary>Registers cross-cutting adapters: JWT auth, hashing, email, file storage, social login.</summary>
    public class ModuleInitializer : IModuleInitializer
    {
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton(TimeProvider.System);

            // ---------- Errors ----------
            services.AddProblemDetails();
            services.AddExceptionHandler<GlobalExceptionHandler>();

            // ---------- JWT ----------
            services.AddOptions<JwtOptions>()
                .Bind(configuration.GetSection(JwtOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
            services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<IOptions<JwtOptions>>((bearer, jwtOptions) =>
                {
                    var jwt = jwtOptions.Value;
                    bearer.MapInboundClaims = false;
                    bearer.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidIssuer = jwt.Issuer,
                        ValidAudience = jwt.Audience,
                        IssuerSigningKey = JwtTokenGenerator.CreateSigningKey(jwt.SigningKey),
                        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ClockSkew = TimeSpan.FromSeconds(30),
                        NameClaimType = AuthClaimTypes.Name,
                        RoleClaimType = AuthClaimTypes.Role
                    };
                });
            services.AddAuthorization();

            services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();

            // ---------- Email ----------
            var emailSection = configuration.GetSection(EmailOptions.SectionName);
            services.Configure<EmailOptions>(emailSection);
            if (string.IsNullOrWhiteSpace(emailSection["Smtp:Host"]))
                services.AddSingleton<IEmailSender, LoggingEmailSender>();
            else
                services.AddSingleton<IEmailSender, SmtpEmailSender>();

            // ---------- File storage ----------
            services.Configure<StorageOptions>(configuration.GetSection(StorageOptions.SectionName));
            services.AddSingleton<LocalFileStorage>();
            services.AddSingleton<IFileStorage>(sp => sp.GetRequiredService<LocalFileStorage>());

            // ---------- Social login ----------
            services.Configure<ExternalAuthOptions>(configuration.GetSection(ExternalAuthOptions.SectionName));
            services.AddSingleton<IExternalAuthValidator, GoogleTokenValidator>();
            services.AddSingleton<IExternalAuthValidator, AppleTokenValidator>();
            services.AddHttpClient<FacebookTokenValidator>(c => c.Timeout = TimeSpan.FromSeconds(10));
            services.AddTransient<IExternalAuthValidator>(sp => sp.GetRequiredService<FacebookTokenValidator>());
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Serve uploaded files (e.g. profile pictures). File names are random GUIDs.
            var storage = app.ApplicationServices.GetRequiredService<LocalFileStorage>();
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(storage.RootPath),
                RequestPath = storage.RequestPath,
                OnPrepareResponse = ctx =>
                {
                    ctx.Context.Response.Headers.XContentTypeOptions = "nosniff";
                    ctx.Context.Response.Headers.CacheControl = "public, max-age=604800";
                }
            });
        }
    }
}
