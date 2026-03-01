namespace StudyConfigurationWizard.Infrastructure.DbContexts
{
    public class ConnectionStringResolver : IConnectionStringResolver
    {
        private readonly IConfiguration _configuration;

        public ConnectionStringResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public Task<string> ResolveAsync(string databaseName)
        {
            var connectionString = _configuration.GetConnectionString(databaseName);
            return Task.FromResult(connectionString);
        }
    }
}
