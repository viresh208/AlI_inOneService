using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NewApplication.Models.Entities;
using NewApplication.Repository.Interface;
using StudyConfigurationWizard.Infrastructure.DbContexts;
using StudyConfigurationWizard.Infrastructure.Utilities;

namespace NewApplication.Repository
{
    public class UserRegistrationRepository:DbRepository, IUserRegistrationRepository, IURepository
    {
        public UserRegistrationRepository(IDbContextFactory dbContextFactory, IConnectionStringResolver connectionStringResolver) :
           base(dbContextFactory, connectionStringResolver,"AllInOneServices")
        {

        }

        public async Task AddUserRegistrationAsync(User user,CancellationToken cancellationToken, bool isUpdate = false)
        {
            try
            {
                if (!isUpdate)
                {
                    Add(user);
                }
                else
                {

                    _dbContext.Entry(user).State = EntityState.Modified;
                }

                await SaveChangesAsync(cancellationToken);
            }
            catch (InvalidOperationException ex)
            {
                // Handle EF Core tracking conflict
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<List<User>> GetAllUsersAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.Users.ToListAsync();
        }

        public async Task<User> GetUserDetailsByRequestedUid(Guid Uid,CancellationToken cancellationToken)
        {
            return await _dbContext.Users.Where(u => u.Uid == Uid).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<User> EditUsersByUid(Guid requestedUid,CancellationToken cancellationToken)
        {
            return await GetQuery<User>().Where(u => u.Uid == requestedUid).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<User> GetUserDetailsByRequestedUserUid(Guid userUid,CancellationToken cancellationToken)
        {
            return await GetQuery<User>().Where(u => u.Uid == userUid).FirstOrDefaultAsync(cancellationToken);
        }
    }
}
