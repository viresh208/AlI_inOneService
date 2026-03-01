using StudyConfigurationWizard.Infrastructure.MicroPlatform;

namespace StudyConfigurationWizard.Infrastructure.DbContexts
{
    public interface IConnectionStringResolver : IService
    {
        Task<string> ResolveAsync(string key);
    }
}
