using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using NewApplication.Models.DTO_S.Request;
using NewApplication.Models.Entities;
using NewApplication.Repository.Interface;
using StudyConfigurationWizard.Infrastructure.DbContexts;
using StudyConfigurationWizard.Infrastructure.Utilities;

namespace NewApplication.Repository
{
    public class LoginRepository: DbRepository, ILoginRepository,IURepository
    {
        public LoginRepository(IDbContextFactory dbContextFactory, IConnectionStringResolver connectionStringResolver) :
           base(dbContextFactory, connectionStringResolver, "AllInOneServices")
        {

        }

        public async Task<User> AuthenticationRequest(LoginRequests loginRequest,CancellationToken cancellationToken)
        {
            var result = await _dbContext.Users.Where(u => u.Email == loginRequest.Email && u.PasswordHash == loginRequest.PasswordHash).FirstOrDefaultAsync(cancellationToken);
            return result;
        }
    }
}
