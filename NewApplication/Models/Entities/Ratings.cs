using Microsoft.EntityFrameworkCore;
using StudyConfigurationWizard.Infrastructure.MicroPlatform;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.Data.EFCore.Conventions;

namespace NewApplication.Models.Entities
{

    [TableName("config", "Ratings")]
    [Index(nameof(Uid), IsUnique = true)]
    public class Ratings:EntityBase
    {
        public Ratings(Guid requestedUid):this() 
        {
            Uid = requestedUid;
        }

        public Ratings()
        {

        }

        public Guid BookingId { get; set; }
        public Guid UserId { get; set; }
        public Guid ProviderId { get; set; }

        public int Score { get; set; }   // 1–5
        public string Comment { get; set; }

        public virtual Booking Bookings { get; set; }
        public virtual User Users { get; set; }
        public virtual Provider Providersss { get; set; }

    }
}
