using NewApplication.Models.enums;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;

namespace NewApplication.Service.Interface
{
    public interface INotificationService
    {
        Task NotifyAsync(
        Guid? userId,
        Guid? providerId,
        Guid bookingId,
        NotificationType type,
        string title,
        string message,
        CancellationToken ct);

        Task<IApiResult> GetUserNotifications(Guid userId, CancellationToken cancellationToken);
        Task<IApiResult> GetProviderNotifications(Guid providerId, CancellationToken cancellationToken);
    }
}
