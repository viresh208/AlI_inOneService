using Microsoft.EntityFrameworkCore;
using NewApplication.Models.Entities;
using NewApplication.Repository.Interface;
using StudyConfigurationWizard.Infrastructure.DbContexts;
using StudyConfigurationWizard.Infrastructure.Utilities;

namespace NewApplication.Repository
{
    public class AddressesRepository:DbRepository, IAddressesRepository,IURepository
    {
        public AddressesRepository(IDbContextFactory dbContextFactory, IConnectionStringResolver connectionStringResolver) :
           base(dbContextFactory, connectionStringResolver, "AllInOneServices")
        {

        }
       

        public async Task AddressesRepositoryAsync(Addresses addresses,CancellationToken cancellationToken,bool isUpdate= false)
        {
            if (!isUpdate)
            {
                Add(addresses);
            }
            else
            {
                _dbContext.Entry(addresses).State = EntityState.Modified;
            }
            await _dbContext.SaveChangesAsync();
        }

        public async Task<Addresses> GetAddressDetailsByAddressUid(Guid addressUid,CancellationToken cancellationToken)
        {
            try
            {
                return await _dbContext.Address.Where(u => u.Uid == addressUid).FirstOrDefaultAsync(cancellationToken);
            }
            catch (Exception ex) { throw; }
        }
    }
}
