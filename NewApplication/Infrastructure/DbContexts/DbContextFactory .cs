using Microsoft.EntityFrameworkCore;

namespace StudyConfigurationWizard.Infrastructure.DbContexts
{
    public class DbContextFactory : IDbContextFactory
    {
        //private readonly string connectionstring;

        //public DbContextFactory(string connectionstring)
        //{
        //    this.connectionstring = connectionstring;   
        //}

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer(connectionstring);
        //    optionsBuilder.UseLazyLoadingProxies();
        //}

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //}

        public TDbContext Create<TDbContext>(string connectionString) where TDbContext : DbContext
        {
            var optionsBuilder = new DbContextOptionsBuilder<TDbContext>();
            optionsBuilder.UseSqlServer(connectionString);
            optionsBuilder.UseLazyLoadingProxies();

            try
            {
                return (TDbContext)Activator.CreateInstance(typeof(TDbContext), optionsBuilder.Options);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to create instance of {typeof(TDbContext).Name}. Ensure it has a constructor accepting DbContextOptions.", ex);
            }
        }



    }
}
