using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Splivo.Infrastructure.Modules
{
    /// <summary>
    /// Implemented once per module assembly. Lets each module register its own
    /// services and (optionally) middleware without the host knowing the details.
    /// </summary>
    public interface IModuleInitializer
    {
        void ConfigureServices(IServiceCollection serviceCollection, IConfiguration configuration);

        void Configure(IApplicationBuilder app, IWebHostEnvironment env);
    }
}
