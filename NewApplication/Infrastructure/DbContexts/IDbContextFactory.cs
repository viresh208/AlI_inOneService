using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace StudyConfigurationWizard.Infrastructure.DbContexts
{
    public interface IDbContextFactory
    {
        TDbContext Create<TDbContext>(string connectionString) where TDbContext : DbContext;

    }
}
