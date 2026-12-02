using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Splivo.Infrastructure.Modules;
using Splivo.Module.Service.Account;
using Splivo.Module.Service.Auth;
using Splivo.Module.Service.Emails;
using Splivo.Module.Service.UserList;

namespace Splivo.Module.Service
{
    public class ModuleInitializer : IModuleInitializer
    {
        public void ConfigureServices(IServiceCollection serviceCollection, IConfiguration configuration)
        {
            serviceCollection.AddOptions<AuthOptions>()
                .Bind(configuration.GetSection(AuthOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();
            serviceCollection.Configure<ClientAppOptions>(configuration.GetSection(ClientAppOptions.SectionName));

            serviceCollection.AddSingleton<UserProfileMapper>();
            serviceCollection.AddScoped<IAccountEmailService, AccountEmailService>();
            serviceCollection.AddScoped<IUserTokenService, UserTokenService>();
            serviceCollection.AddScoped<ITokenService, TokenService>();
            serviceCollection.AddScoped<IAccountService, AccountService>();
            serviceCollection.AddScoped<IAuthService, AuthService>();
            serviceCollection.AddScoped<IUserService, UserService>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
        }
    }
}
