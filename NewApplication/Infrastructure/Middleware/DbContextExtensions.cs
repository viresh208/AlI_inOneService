using Microsoft.EntityFrameworkCore;
using StudyConfigurationWizard.Infrastructure.DbContexts;

namespace StudyConfigurationWizard.Infrastructure.Middleware
{
    public static class DbContextExtensions
    {
        public static IServiceCollection AddCustomDbContexts(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<AllInOneServices>(options =>
                options.UseSqlServer(configuration.GetConnectionString("AllInOneServices"))
                       .UseLazyLoadingProxies());

            return services;
        }
    }
}
