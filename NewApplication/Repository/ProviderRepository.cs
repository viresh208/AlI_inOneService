using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.Identity.Client;
using NewApplication.Models.Entities;
using NewApplication.Repository.Interface;
using StudyConfigurationWizard.Infrastructure.DbContexts;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.Utilities;

namespace NewApplication.Repository
{
    public class ProviderRepository:DbRepository, IProviderRepository,IURepository
    {
        public ProviderRepository(IDbContextFactory dbContextFactory, IConnectionStringResolver connectionStringResolver) :
           base(dbContextFactory, connectionStringResolver, "AllInOneServices")
        {

        }

        public async Task AddProviderRepository(Provider provider,CancellationToken cancellationToken,bool IsActive = false)
        {
            try
            {
                if (!IsActive)
                {
                    Add(provider);
                }
                else
                {
                    _dbContext.Entry(provider).State = EntityState.Modified;
                }
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex) { }
        }

        public async Task<List<Provider>> GetAllProviderDetails(CancellationToken cancellationToken)
        {
            return await _dbContext.Providers.Where(u => u.Status == "Pending").
                Include(pr => pr.Servicees).ToListAsync(cancellationToken);
        }

        public async Task<Provider> AdminApproveRepositoryAsync(Guid requestedUid,CancellationToken cancellationToken)
        {
            var provider = await _dbContext.Providers.Where(u => u.Uid == requestedUid).FirstOrDefaultAsync(cancellationToken);

            if (provider == null)
            {
                return null;
            }

            var user = await _dbContext.Users.Where(u => u.Uid == provider.UserID).FirstOrDefaultAsync(cancellationToken);
            if (user == null)
            {
               throw new Exception("User not found for this provider");
            }

            provider.Status = "Approved";
            user.Role = "Provider";
            _dbContext.Entry(provider).State = EntityState.Modified;
            _dbContext.Entry(user).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();
            return provider;
        }

        public async Task<Provider> AdminBlockRepositoryAsync(Guid requestedUid,CancellationToken cancellationToken)
        {
            var result = await GetQuery<Provider>().Where(u => u.Uid == requestedUid).FirstOrDefaultAsync(cancellationToken);
            if (result != null)
            {
                result.Status = "Blocked";
                _dbContext.Entry(result).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
            }
            return result;
        }

        public async Task<Provider> UpdateIsAvialableRepositoryAsync(Guid Uid,bool isAvailbale,CancellationToken cancellationToken)
        {
            var result = await GetQuery<Provider>().Where(u => u.Uid == Uid).FirstOrDefaultAsync(cancellationToken);
            if (result != null)
            { 
                 result.isAvailable = isAvailbale;
                _dbContext.Entry(result).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
            }
            return result;
        }

        public async Task<Provider> GetOnlineProvidersByUid(Guid providersUid,CancellationToken cancellationToken)
        {
            return await _dbContext.Providers.Where(u => u.Uid == providersUid).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Provider> GetByUidAsync(Guid providerUid, CancellationToken cancellationToken)
        {
            return await _dbContext.Providers.Where(u => u.Uid == providerUid).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Provider> GetRatingsByUidAsync(Guid providerUid, CancellationToken cancellationToken)
        {
            return await _dbContext.Providers.Where(u => u.Uid == providerUid).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Provider> GetProviderDetailsResponseByuserUid(Guid userId,CancellationToken cancellationToken)
        {
            return await _dbContext.Providers.Where(u => u.UserID == userId).FirstOrDefaultAsync(cancellationToken);
        }
        public async Task SaveRatingChangesAsync(CancellationToken cancellationToken)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
