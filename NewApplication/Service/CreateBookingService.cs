using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NewApplication.Models.DTO_S.Request;
using NewApplication.Models.DTO_S.Response;
using NewApplication.Models.Entities;
using NewApplication.Models.enums;
using NewApplication.Repository.Interface;
using NewApplication.Service.Interface;
using StudyConfigurationWizard.Data.DTO.Response;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.Utilities;

namespace NewApplication.Service
{
    public class CreateBookingService:ICreateBookingService,IUService
    {
        private readonly IMapper _mapper;
        private readonly ICreateBookingRepository _createBookingRepository;
        private readonly INotificationService _notificationService;
        private readonly IProviderRepository _providerRepository;
        public CreateBookingService(IMapper mapper, IProviderRepository providerRepository, ICreateBookingRepository createBookingRepository, INotificationService notificationService) 
        { 
          _mapper = mapper;
          _createBookingRepository = createBookingRepository;
          _notificationService = notificationService;
          _providerRepository = providerRepository;
        }

        public async Task<IApiResult> CreateBookingAsync(CreateBookingRequest createBookingRequest,Guid uid,CancellationToken cancellationToken)
        {
            IApiResult result;
            //var mappingResult = _mapper.Map<Booking>(createBookingRequest);
            var mappingResult = new Booking
            {
                UserId = uid,
                ServiceId = createBookingRequest.ServiceId,
                AddressId = createBookingRequest.AddressId,
                ScheduledDate = createBookingRequest.ScheduledDate,
                Status = BookingStatus.CREATED,
                TotalAmount = 500,
                IsPaid = PaymentStatus.PENDING,
                TimeSlot = createBookingRequest.TimeSlot
            };
            await _createBookingRepository.CreateBookingRepositoryAsync(mappingResult,cancellationToken);
            await _notificationService.NotifyAsync(
    userId: mappingResult.UserId,
    providerId: null,
    bookingId: mappingResult.Uid,
    type: NotificationType.BookingCreated,
    title: "Booking Created",
    message: "Your booking has been created successfully",
    cancellationToken);

            return result = new AllInOneServicesResponse(mappingResult.Uid);
        }

        public async Task<IApiResult> AssignProviderServiceAsync(Guid bookingUid,Guid providerUid,CancellationToken cancellationToken)//change methode name later to AssignProviderByAdminAsync(...)
        {
            var booking = await _createBookingRepository.GetBookingResponseByUid(bookingUid,providerUid,cancellationToken);
           // var providerId = await _providerRepository.GetProviderDetailsResponseByuserUid(providerUid, cancellationToken);
            if (booking == null)
                return ApiResult.Fail("Booking not found");

            if (booking.Status != BookingStatus.CREATED)
                return ApiResult.Fail("Booking cannot be assigned");

            booking.ProviderId = providerUid;
            booking.Status = BookingStatus.ASSIGNED;

            await _createBookingRepository.SaveChangesAsync(cancellationToken);

            await _notificationService.NotifyAsync(
    userId: booking.UserId,
    providerId: booking.ProviderId,
    bookingId: booking.Uid,
    type: NotificationType.ProviderAssigned,
    title: "Provider Assigned",
    message: "A service provider has been assigned to your booking",
    cancellationToken);

            return new AllInOneServicesResponse(booking.Uid);
        }

        public async Task<IApiResult> OnTheWayServicesAsync(Guid bookingUid,Guid providerUid,CancellationToken cancellationToken)
        {
            var booking = await _createBookingRepository.GetBookingDetailsByUidandProviderUid(bookingUid,providerUid,cancellationToken);
            var providerId = await _providerRepository.GetProviderDetailsResponseByuserUid(providerUid, cancellationToken);
            if (booking.ProviderId != providerId.Uid)
                throw new Exception("Unauthorized");

            if (booking.Status != BookingStatus.ASSIGNED)
                throw new Exception("Invalid state");

            booking.Status = BookingStatus.ON_THE_WAY;
            await _createBookingRepository.SaveChangesAsync(cancellationToken);
            await _notificationService.NotifyAsync(
    userId: booking.UserId,
    providerId: booking.ProviderId,
    bookingId: booking.Uid,
    type: NotificationType.ProviderOnTheWay,
    title: "Provider On The Way",
    message: "Your service provider is on the way",
   cancellationToken);

            return new AllInOneServicesResponse(booking.Uid);
        }

        public async Task<IApiResult> InProgressWorkAsync(Guid bookingUid,Guid providerUid,CancellationToken cancellationToken)
        {
            var booking = await _createBookingRepository.GetOntheWayBookingDetailsByUidAsync(bookingUid, providerUid, cancellationToken);
            var providerId = await _providerRepository.GetProviderDetailsResponseByuserUid(providerUid, cancellationToken);
            if (booking.ProviderId != providerId.Uid)
                throw new Exception("Unauthorized");

            if (booking.Status != BookingStatus.ON_THE_WAY)
                throw new Exception("Invalid state");

            booking.Status = BookingStatus.IN_PROGRESS;
            await _createBookingRepository.SaveChangesAsync(cancellationToken);
            await _notificationService.NotifyAsync(
    userId: booking.UserId,
    providerId: booking.ProviderId,
    bookingId: booking.Uid,
    type: NotificationType.WorkInProgress,
    title: "Work Started",
    message: "Your service work has started",
    cancellationToken);
            return new AllInOneServicesResponse(booking.Uid);
        }

        public async Task<IApiResult> CompletedWrorkAsync(Guid bookingUid, Guid providerUid, CancellationToken cancellationToken)
        {
            var booking = await _createBookingRepository.GetInProgressBookingDetailsByUidAsync(bookingUid, providerUid, cancellationToken);
            var providerId = await _providerRepository.GetProviderDetailsResponseByuserUid(providerUid, cancellationToken);
            if (booking.ProviderId != providerId.Uid)
                throw new Exception("Unauthorized");

            if(booking.Status != BookingStatus.IN_PROGRESS)
                throw new Exception("Invalid state");

            booking.Status = BookingStatus.COMPLETED;

            await _createBookingRepository.SaveChangesAsync(cancellationToken);
            await _notificationService.NotifyAsync(
    userId: booking.UserId,
    providerId: booking.ProviderId,
    bookingId: booking.Uid,
    type: NotificationType.BookingCompleted,
    title: "Booking Completed",
    message: "Your booking has been completed successfully",
    cancellationToken);

            return new AllInOneServicesResponse(booking.Uid);
        }

        public async Task<IApiResult> CancelUserBookingServiceAsync(Guid bookingId,Guid uid,CancellationToken cancellationToken)
        {
            var booking = await _createBookingRepository.GetBookingDetailsByUid(bookingId,uid,cancellationToken);
           
            if (booking == null)
                throw new Exception("Booking not found");

            if (booking.UserId != uid)
                return ApiResult.Fail("Unauthorized");

            if (booking.Status != BookingStatus.CREATED &&
                booking.Status != BookingStatus.ASSIGNED)
                return ApiResult.Fail("Cannot cancel at this stage");

            booking.Status = BookingStatus.CANCELLED;

            await _createBookingRepository.SaveChangesAsync(cancellationToken);
            return new AllInOneServicesResponse(booking.Uid);
        }

        public async Task<IApiResult> CancelProviderBookingServiceAsync(Guid bookingUid,Guid providerUid,CancellationToken cancellationToken)
        {
            var booking = await _createBookingRepository.GetUserBookingDetailsByUid(bookingUid,cancellationToken);
            var providerId = await _providerRepository.GetProviderDetailsResponseByuserUid(providerUid, cancellationToken);
            if (booking == null)
                return ApiResult.Fail("Booking not found");

            if (booking.ProviderId != providerId.Uid)
                return ApiResult.Fail("Unauthorized provider");

            if (booking.Status != BookingStatus.ASSIGNED &&
                booking.Status != BookingStatus.ON_THE_WAY)
                return ApiResult.Fail("Cannot cancel at this stage");   

            booking.Status = BookingStatus.CANCELLED;

            await _createBookingRepository.SaveChangesAsync(cancellationToken);
            return new AllInOneServicesResponse(booking.Uid);

        }

        public async Task<IApiResult> GetMyBookingDetails(Guid uid,CancellationToken cancellationToken)
        {
            var userDetails = await _createBookingRepository.GetUserDetailsByUid(uid,cancellationToken);
            if (!userDetails.Any())
                return ApiResult.Fail("No bookings found");

            return new AllInOneServicesResponse(userDetails);
        }

        public async Task<IApiResult> UpdateBookedStatusAsync(Guid uid,BookingStatus status,CancellationToken cancellationToken)
        {
            var booking = await _createBookingRepository.GetBookingDetailsRepositoryAsync(uid,status,cancellationToken);
            booking.Status = status;

            if (status == BookingStatus.COMPLETED)

                booking.IsPaid = PaymentStatus.PAID;
            await _createBookingRepository.SaveChangesAsync(cancellationToken);
            return new AllInOneServicesResponse(booking.Uid);
        }

        public async Task<IApiResult> GetAllServiceBookingAsync(CancellationToken cancellationToken)
        {
            try
            {
                var allBookingDetails = await _createBookingRepository.GetAllBookingHistoryRepositoryAsync(cancellationToken);
                var mappingResult = _mapper.Map<List<BookingDetailsResponse>>(allBookingDetails);
                return new AllInOneServicesResponse(mappingResult);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
