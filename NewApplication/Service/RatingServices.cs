using Azure.Core;
using NewApplication.Models.DTO_S.Request;
using NewApplication.Models.Entities;
using NewApplication.Models.enums;
using NewApplication.Repository.Interface;
using NewApplication.Service.Interface;
using StudyConfigurationWizard.Data.DTO.Response;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.Utilities;

namespace NewApplication.Service
{
    public class RatingServices:IRatingServices,IUService
    {
        private readonly ICreateBookingRepository _createBookingRepository;
        private readonly IRatingRepository _ratingRepository;
        private readonly IProviderRepository _providerRepository;
        public RatingServices(ICreateBookingRepository createBookingRepository, IRatingRepository ratingRepository, IProviderRepository providerRepository)
        { 
           _createBookingRepository = createBookingRepository;
            _ratingRepository = ratingRepository;
            _providerRepository = providerRepository;
        }

        public async Task<IApiResult> RatingUserAsync(Guid userId,CreateRatingRequest createRatingRequest,CancellationToken cancellationToken)
        {
            var booking = await _createBookingRepository.GetBookingDetailsForRatingByUid(createRatingRequest.BookingId,cancellationToken);
            if (booking == null)
                return ApiResult.Fail("Booking not found");

            if (booking.UserId != userId)
                return ApiResult.Fail("Unauthorized");

            if (booking.Status != BookingStatus.COMPLETED)
                return ApiResult.Fail("You can rate only completed bookings");

            bool alreadyRated = await _ratingRepository.GetDetailsByAlreadyRating(createRatingRequest.BookingId,cancellationToken);
            if (alreadyRated)
                return ApiResult.Fail("Rating already submitted");

            var rating = new Ratings
            {
                BookingId = booking.Uid,
                UserId = userId,
                ProviderId = booking.ProviderId.Value,
                Score = createRatingRequest.Score,
                Comment = createRatingRequest.Comment
            };

            await _ratingRepository.SaveRatingFromUser(rating,cancellationToken);
            await UpdateProviderAverageRatingAsync(booking.ProviderId.Value,cancellationToken);
            return new AllInOneServicesResponse("Rating submitted successfully");
        }

        private async Task UpdateProviderAverageRatingAsync(
    Guid providerId,
    CancellationToken cancellationToken)
        {
            // Get new average
            var avgRating =
                await _ratingRepository.GetAverageRatingByProviderIdAsync(
                    providerId,
                    cancellationToken);

            // Update provider
            var provider =
                await _providerRepository.GetRatingsByUidAsync(
                    providerId,
                    cancellationToken);

            provider.RatingAverage = (decimal)Math.Round(avgRating, 1);

            await _providerRepository.SaveRatingChangesAsync(cancellationToken);
        }

    }
}
