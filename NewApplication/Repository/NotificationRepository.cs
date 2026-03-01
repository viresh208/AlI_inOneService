using Microsoft.EntityFrameworkCore;
using NewApplication.Models.Entities;
using NewApplication.Repository.Interface;
using StudyConfigurationWizard.Infrastructure.DbContexts;
using StudyConfigurationWizard.Infrastructure.Utilities;

namespace NewApplication.Repository
{
    public class NotificationRepository:DbRepository,INotificationRepository,IURepository
    {
        public NotificationRepository(IDbContextFactory dbContextFactory, IConnectionStringResolver connectionStringResolver) :
           base(dbContextFactory, connectionStringResolver, "AllInOneServices")
        {

        }

        public async Task SaveNotificationAsync(Notifications notifications,CancellationToken cancellationToken)
        {
            Add(notifications);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<Notifications>> GetUserNotificationsAsync(Guid userId,CancellationToken cancellationToken)
        {
            return await _dbContext.Notifications.Where(u => u.UserId == userId).ToListAsync(cancellationToken);
        }

        public async Task<List<Notifications>> GetProviderNotificationsAsync(Guid providerId, CancellationToken cancellationToken)
        {
            return await _dbContext.Notifications.Where(u => u.ProviderId == providerId).ToListAsync(cancellationToken);
        }
    }
}
