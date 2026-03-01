using Microsoft.Extensions.DependencyInjection;
using StudyConfigurationWizard.Infrastructure.Utilities;
using System.Reflection;

namespace StudyConfigurationWizard.Infrastructure.Middleware
{
    public static class DependencyServiceInjectionExtensions
    {

        public static void RegisterServices(IServiceCollection services)
        {

            var assembly = Assembly.GetExecutingAssembly();

            // Register services
            RegisterByMarkerInterface<IUService>(services, assembly);


            // Register repositories
            RegisterByMarkerInterface<IURepository>(services, assembly);



        }
        private static void RegisterByMarkerInterface<TMarker>(IServiceCollection services, Assembly assembly)
        {
            var implementations = assembly.GetTypes()
                .Where(t => typeof(TMarker).IsAssignableFrom(t) && t.IsClass && !t.IsAbstract);

            foreach (var implementation in implementations)
            {
                var serviceInterfaces = implementation.GetInterfaces()
                    .Where(i => i != typeof(TMarker) && !i.IsGenericType);

                foreach (var serviceInterface in serviceInterfaces)
                {
                    services.AddScoped(serviceInterface, implementation);
                }
            }
        }


    }
}
