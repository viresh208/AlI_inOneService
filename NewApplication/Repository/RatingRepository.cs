using Microsoft.EntityFrameworkCore;
using NewApplication.Models.Entities;
using NewApplication.Repository.Interface;
using StudyConfigurationWizard.Infrastructure.DbContexts;
using StudyConfigurationWizard.Infrastructure.Utilities;

namespace NewApplication.Repository
{
    public class RatingRepository:DbRepository, IRatingRepository,IURepository
    {
        public RatingRepository(IDbContextFactory dbContextFactory, IConnectionStringResolver connectionStringResolver) :
           base(dbContextFactory, connectionStringResolver, "AllInOneServices")
        {

        }

        public async Task<bool> GetDetailsByAlreadyRating(Guid bookingId,CancellationToken cancellationToken)
        {
            return await _dbContext.Ratingss.AnyAsync(u => u.BookingId == bookingId,cancellationToken);
        }

        public async Task SaveRatingFromUser(Ratings ratings,CancellationToken cancellationToken)
        {
            Add(ratings);
            await _dbContext.SaveChangesAsync(cancellationToken);   
        }

        public async Task<double> GetAverageRatingByProviderIdAsync(Guid providerId,CancellationToken cancellationToken)
        {
            return await _dbContext.Ratingss
        .Where(r => r.ProviderId == providerId)
        .AverageAsync(r => r.Score, cancellationToken);
        }
    }
}
