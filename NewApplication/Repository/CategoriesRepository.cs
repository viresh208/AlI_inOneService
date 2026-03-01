using Microsoft.EntityFrameworkCore;
using NewApplication.Models.Entities;
using NewApplication.Repository.Interface;
using StudyConfigurationWizard.Infrastructure.DbContexts;
using StudyConfigurationWizard.Infrastructure.Utilities;

namespace NewApplication.Repository
{
    public class CategoriesRepository:DbRepository, ICategoriesRepository,IURepository
    {
        public CategoriesRepository(IDbContextFactory dbContextFactory, IConnectionStringResolver connectionStringResolver) :
           base(dbContextFactory, connectionStringResolver, "AllInOneServices")
        {

        }

        public async Task AddCategoriesAsync(Categories categories,CancellationToken cancellationToken,bool isActive = false)
        {
            if (!isActive)
            {
                Add(categories);
            }
            else
            {
                _dbContext.Entry(categories).State = EntityState.Modified;
            }
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Categories>> GetAllRepositoriesAsync(CancellationToken cancellationToken)
        {
            var result = await _dbContext.Categoriess.Where(u => u.isActive).ToListAsync(cancellationToken);
            return result;
        }

        public async Task<Categories> GetCategoriesByUidRepositoryAsync(Guid requestedUid,CancellationToken cancellationToken)
        {
            return await GetQuery<Categories>().Where(u => u.Uid == requestedUid && u.isActive).FirstOrDefaultAsync(cancellationToken);

        }

        public async Task<Categories> DeleteCategoriesRepositoryAsync(Guid requestedUid,CancellationToken cancellationToken)
        {
            var result = await _dbContext.Categoriess.Where(u => u.Uid == requestedUid).FirstOrDefaultAsync(cancellationToken);
            if (result != null)
            {
                _dbContext.Categoriess.Remove(result);
                await _dbContext.SaveChangesAsync();
            }
            return result;
        }

        public async Task<Categories> GetCategoriesByUidAsync(Guid requestedUid,CancellationToken cancellationToken)
        {
            return await GetQuery<Categories>().Where(u => u.Uid == requestedUid).FirstOrDefaultAsync(cancellationToken);
        }
    }
}
