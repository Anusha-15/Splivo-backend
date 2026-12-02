using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Splivo.Infrastructure.Modules
{
    public static class ModuleExtensions
    {
        /// <summary>
        /// Finds every <see cref="IModuleInitializer"/> in the given assemblies, lets it
        /// register its services and keeps it so <see cref="UseModules"/> can run it later.
        /// </summary>
        public static IServiceCollection AddModules(
            this IServiceCollection services,
            IConfiguration configuration,
            params Assembly[] moduleAssemblies)
        {
            var initializerTypes = moduleAssemblies
                .Distinct()
                .SelectMany(a => a.GetTypes())
                .Where(t => t is { IsClass: true, IsAbstract: false }
                            && typeof(IModuleInitializer).IsAssignableFrom(t));

            foreach (var type in initializerTypes)
            {
                var initializer = (IModuleInitializer)Activator.CreateInstance(type)!;
                initializer.ConfigureServices(services, configuration);
                services.AddSingleton(initializer);
            }

            return services;
        }

        public static IApplicationBuilder UseModules(this IApplicationBuilder app, IWebHostEnvironment env)
        {
            foreach (var initializer in app.ApplicationServices.GetServices<IModuleInitializer>())
            {
                initializer.Configure(app, env);
            }

            return app;
        }
    }
}
