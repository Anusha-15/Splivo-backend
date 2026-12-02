using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Splivo.Infrastructure;
using Splivo.Infrastructure.Modules;
using Splivo.Module.Data.Data;

namespace Splivo.Module.Data
{
    /// <summary>
    /// Registers repositories. The DbContext itself (provider, connection string, migrations
    /// assembly) is registered by the host, which owns those decisions.
    /// </summary>
    public class ModuleInitializer : IModuleInitializer
    {
        public void ConfigureServices(IServiceCollection serviceCollection, IConfiguration configuration)
        {
            serviceCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            serviceCollection.AddScoped(typeof(IRepositoryWithTypedId<,>), typeof(RepositoryWithTypedId<,>));
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
        }
    }
}
