using NewApplication.Models.DTO_S.Request;
using NewApplication.Models.enums;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;

namespace NewApplication.Service.Interface
{
    public interface ICreateBookingService
    {
        Task<IApiResult> CreateBookingAsync(CreateBookingRequest createBookingRequest, Guid uid, CancellationToken cancellationToken);
        Task<IApiResult> AssignProviderServiceAsync(Guid bookingUid, Guid providerUid, CancellationToken cancellationToken);
        Task<IApiResult> CancelUserBookingServiceAsync(Guid bookingId,Guid uid, CancellationToken cancellationToken);
        Task<IApiResult> GetMyBookingDetails(Guid uid, CancellationToken cancellationToken);
        Task<IApiResult> UpdateBookedStatusAsync(Guid uid, BookingStatus status, CancellationToken cancellationToken);
        Task<IApiResult> OnTheWayServicesAsync(Guid bookingUid, Guid providerUid, CancellationToken cancellationToken);
        Task<IApiResult> InProgressWorkAsync(Guid bookingUid, Guid providerUid, CancellationToken cancellationToken);
        Task<IApiResult> CompletedWrorkAsync(Guid bookingUid, Guid providerUid, CancellationToken cancellationToken);
        Task<IApiResult> CancelProviderBookingServiceAsync(Guid bookingUid, Guid providerUid, CancellationToken cancellationToken);
        Task<IApiResult> GetAllServiceBookingAsync(CancellationToken cancellationToken);
    }
}
