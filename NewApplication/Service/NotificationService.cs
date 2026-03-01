using NewApplication.Models.Entities;
using NewApplication.Models.enums;
using NewApplication.Repository.Interface;
using NewApplication.Service.Interface;
using StudyConfigurationWizard.Data.DTO.Response;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.Utilities;
using System.Drawing.Drawing2D;

namespace NewApplication.Service
{
    public class NotificationService:INotificationService,IUService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IProviderRepository _providerRepository;
        public NotificationService(INotificationRepository notificationRepository, IProviderRepository providerRepository) 
        {
        
          _notificationRepository = notificationRepository;
            _providerRepository = providerRepository;
        }

        public async Task NotifyAsync(
        Guid? userId,
        Guid? providerId,
        Guid bookingId,
        NotificationType type,
        string title,
        string message,
        CancellationToken ct)
        {
            var notificationResult = new Notifications
            {
                UserId = userId,
                ProviderId = providerId,
                BookingId = bookingId,
                Type = type,
                Title = title,
                Message = message,
                IsRead = false,
            };

            await _notificationRepository.SaveNotificationAsync(notificationResult,ct);
        }

        public async Task<IApiResult> GetUserNotifications(Guid userId,CancellationToken cancellationToken)
        {
            var notifications = await _notificationRepository.GetUserNotificationsAsync(userId,cancellationToken);
            return new AllInOneServicesResponse(
        notifications.Select(n => new
        {
            n.Uid,
            n.Title,
            n.Message,
            n.IsRead
        })
    );
        }

        public async Task<IApiResult> GetProviderNotifications(Guid providerId, CancellationToken cancellationToken)
        {
            var providerUid = await _providerRepository.GetProviderDetailsResponseByuserUid(providerId,cancellationToken);
            var notifications = await _notificationRepository.GetProviderNotificationsAsync(providerUid.Uid, cancellationToken);
            return new AllInOneServicesResponse(
        notifications.Select(n => new
        {
            n.Uid,
            n.Title,
            n.Message,
            n.IsRead
        })
    );
        }
    }
}
