using Microsoft.EntityFrameworkCore;
using StudyConfigurationWizard.Infrastructure.DbContexts;
using StudyConfigurationWizard.Infrastructure.MicroPlatform;

namespace NewApplication.Repository
{
    public abstract class DbRepository: CoreGenericRepository<AllInOneServices>, IRepository
    {
        public AllInOneServices AllInOneServices { get; set; }
        protected DbRepository(IDbContextFactory dbContextFactory, IConnectionStringResolver connectionStringResolver, string databaseName)
            : base(dbContextFactory.Create<AllInOneServices>(connectionStringResolver.ResolveAsync(databaseName).GetAwaiter().GetResult()))
        {
            AllInOneServices = _dbContext as AllInOneServices; //  Cast to SCWDbContext

        }
    }
}
