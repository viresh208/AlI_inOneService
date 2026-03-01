using Microsoft.EntityFrameworkCore;
using NewApplication.Models.Entities;
using NewApplication.Repository.Interface;
using StudyConfigurationWizard.Infrastructure.DbContexts;
using StudyConfigurationWizard.Infrastructure.Utilities;

namespace NewApplication.Repository
{
    public class ServiceRepository:DbRepository, IServiceRepository,IURepository
    {
        public ServiceRepository(IDbContextFactory dbContextFactory, IConnectionStringResolver connectionStringResolver) :
           base(dbContextFactory, connectionStringResolver, "AllInOneServices")
        {

        }

         public async Task AddServiceRepoAsync(Servicee servicee,CancellationToken cancellationToken,bool isUpdate = false)
         {
            if (!isUpdate)
            {
                Add(servicee);
            }
            else
            {
                _dbContext.Entry(servicee).State = EntityState.Modified;
            }
            await _dbContext.SaveChangesAsync();
         }

        public async Task<Servicee> GetServiceByUid(Guid requestedUid,CancellationToken cancellationToken)
        {
            var result = await GetQuery<Servicee>().Where(u => u.Uid == requestedUid).FirstOrDefaultAsync(cancellationToken);
            return result;
        }

        public async Task<List<Servicee>> GetAllRepositoryAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.serviceses.Where(u => u.isActive).ToListAsync();
        }

        public async Task<Servicee> GetServicesByUid(Guid requestedUid,CancellationToken cancellationToken)
        {
            return await _dbContext.serviceses.Where(u => u.Uid == requestedUid && u.isActive).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<Servicee>> GetCategoriesByUid(Guid categoriesUid,CancellationToken cancellationToken)
        {
            return await _dbContext.serviceses.Where(u => u.CategoryId == categoriesUid && u.isActive).ToListAsync(cancellationToken);
        }

        public async Task<Servicee> DeleteServiceByUid(Guid deleteUid,CancellationToken cancellationToken)
        {
            var result = await _dbContext.serviceses.Where(u => u.Uid == deleteUid).FirstOrDefaultAsync(cancellationToken);
            if (result != null)
            {
                _dbContext.serviceses.Remove(result);
                await _dbContext.SaveChangesAsync();
            }
            return result;
        }

        public async Task<Servicee> GetServicesDetailsByServUid(Guid servicesUid,CancellationToken cancellationToken)
        {
            return await _dbContext.serviceses.Where(u => u.Uid == servicesUid).FirstOrDefaultAsync(cancellationToken);
        }
    }
}
