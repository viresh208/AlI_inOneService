using NewApplication.Models.DTO_S.Response;
using NewApplication.Models.Entities;
using NewApplication.Models.enums;

namespace NewApplication.Repository.Interface
{
    public interface ICreateBookingRepository
    {
        Task CreateBookingRepositoryAsync(Booking booking, CancellationToken cancellationToken, bool isUpdate = false);
        Task<Booking> GetBookingResponseByUid(Guid bookingUid, Guid providerUid, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
        Task<Booking> GetBookingDetailsByUid(Guid bookingId,Guid uid, CancellationToken cancellationToken);
        Task<Booking> GetUserBookingDetailsByUid(Guid bookingUid, CancellationToken cancellationToken);
        Task<List<BookingResponseDto>> GetUserDetailsByUid(Guid uid, CancellationToken cancellationToken);
        Task<Booking> GetBookingDetailsRepositoryAsync(Guid uid, BookingStatus status, CancellationToken cancellationToken);
        Task<Booking> GetBookingDetailsByUidandProviderUid(Guid bookingUid, Guid providerUid, CancellationToken cancellationToken);
        Task<Booking> GetOntheWayBookingDetailsByUidAsync(Guid bookingUid, Guid providerUid, CancellationToken cancellationToken);
        Task<Booking> GetInProgressBookingDetailsByUidAsync(Guid bookingUid, Guid providerUid, CancellationToken cancellationToken);
        Task<List<Booking>> GetAllBookingHistoryStatusCreated(CancellationToken cancellationToken);
        Task<Booking> GetBookingByUidAsync(Guid bookingUid, CancellationToken cancellationToken);
        Task<Booking> GetBookingDetailsForRatingByUid(Guid bookingUId, CancellationToken cancellationToken);
        Task<List<Booking>> GetAllBookingHistoryRepositoryAsync(CancellationToken cancellationToken);
    }
}
