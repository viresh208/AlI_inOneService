using NewApplication.Models.Entities;

namespace NewApplication.Repository.Interface
{
    public interface INotificationRepository
    {
        Task SaveNotificationAsync(Notifications notifications,CancellationToken cancellationToken);
        Task<List<Notifications>> GetUserNotificationsAsync(Guid userId, CancellationToken cancellationToken);
        Task<List<Notifications>> GetProviderNotificationsAsync(Guid providerId, CancellationToken cancellationToken);
    }
}
