using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using NewApplication.Models.DTO_S.Response;
using NewApplication.Models.Entities;
using NewApplication.Models.enums;
using NewApplication.Repository.Interface;
using StudyConfigurationWizard.Infrastructure.DbContexts;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.Utilities;

namespace NewApplication.Repository
{
    public class CreateBookingRepository:DbRepository,ICreateBookingRepository,IURepository
    {
        public CreateBookingRepository(IDbContextFactory dbContextFactory, IConnectionStringResolver connectionStringResolver) :
           base(dbContextFactory, connectionStringResolver, "AllInOneServices")
        {

        }

        public async Task CreateBookingRepositoryAsync(Booking booking,CancellationToken cancellationToken,bool isUpdate = false)
        {
            if (!isUpdate)
            {
                Add(booking);
            }
            else
            {
                _dbContext.Entry(booking).State = EntityState.Modified;
            }
            await _dbContext.SaveChangesAsync();
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<Booking> GetBookingResponseByUid(Guid bookingUid,Guid providerUid,CancellationToken cancellationToken)
        {
            try
            {
                return await _dbContext.Bookingses.Where(u => u.Uid == bookingUid).FirstOrDefaultAsync(cancellationToken);
            }
            catch (Exception ex) 
            {
                throw;
            }
        }

        public async Task<Booking> GetBookingDetailsByUidandProviderUid(Guid bookingUid, Guid providerUid, CancellationToken cancellationToken)
        {
            return await _dbContext.Bookingses.Where(u => u.Uid == bookingUid).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Booking> GetOntheWayBookingDetailsByUidAsync(Guid bookingUid, Guid providerUid, CancellationToken cancellationToken)
        {
            return await _dbContext.Bookingses.Where(u => u.Uid == bookingUid).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Booking> GetInProgressBookingDetailsByUidAsync(Guid bookingUid, Guid providerUid, CancellationToken cancellationToken)
        {
            return await _dbContext.Bookingses.Where(u => u.Uid == bookingUid).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Booking> GetBookingDetailsByUid(Guid bookingId,Guid uid,CancellationToken cancellationToken)
        {
            return await _dbContext.Bookingses.Where(u => u.Uid == bookingId && u.UserId == uid).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Booking> GetUserBookingDetailsByUid(Guid bookingUid,CancellationToken cancellationToken)
        {
            return await _dbContext.Bookingses.Where(u => u.Uid == bookingUid).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<BookingResponseDto>> GetUserDetailsByUid(Guid uid,CancellationToken cancellationToken)
        {
           var result = await _dbContext.Bookingses
                   .Where(x => x.UserId == uid)
                   .OrderByDescending(x => x.CreatedAt)
                   .Select(x => new BookingResponseDto
                   {
                       Uid = x.Uid,
                       ScheduledDate = x.ScheduledDate,
                       TimeSlot = x.TimeSlot,
                       TotalAmount = x.TotalAmount,
                       Status = x.Status.ToString()
                   }).ToListAsync(cancellationToken);

            return result;
        }

        public async Task<Booking> GetBookingDetailsRepositoryAsync(Guid uid,BookingStatus status,CancellationToken cancellationToken)
        {
            try
            {
                return await _dbContext.Bookingses.Where(u => u.Uid == uid).FirstOrDefaultAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<Booking>> GetAllBookingHistoryStatusCreated(CancellationToken cancellationToken)
        {
            return await _dbContext.Bookingses.ToListAsync(cancellationToken);
        }

        public async Task<Booking> GetBookingByUidAsync(Guid bookingUid,CancellationToken cancellationToken) 
        {
            return await _dbContext.Bookingses.Where(u => u.Uid == bookingUid).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Booking> GetBookingDetailsForRatingByUid(Guid bookingUId,CancellationToken cancellationToken)
        {
            return await _dbContext.Bookingses.Where(u => u.Uid == bookingUId).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<Booking>> GetAllBookingHistoryRepositoryAsync(CancellationToken cancellationToken)
        {
            try
            {
                var result = await _dbContext.Bookingses
                    .Include(b => b.Users).
                    Include(b => b.Servicees).
                    Include(b => b.Providers).
                    Include(b => b.Addressess).
                    ToListAsync(cancellationToken);
                return result;
            }
            catch (Exception ex) 
            { throw; }
        }
    }
}
