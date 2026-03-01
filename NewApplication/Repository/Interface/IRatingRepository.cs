using NewApplication.Models.Entities;

namespace NewApplication.Repository.Interface
{
    public interface IRatingRepository
    {
        Task<bool> GetDetailsByAlreadyRating(Guid bookingId, CancellationToken cancellationToken);
        Task SaveRatingFromUser(Ratings ratings, CancellationToken cancellationToken);
        Task<double> GetAverageRatingByProviderIdAsync(Guid providerId, CancellationToken cancellationToken);
    }
}
