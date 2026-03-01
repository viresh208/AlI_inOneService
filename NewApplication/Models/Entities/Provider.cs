using Microsoft.EntityFrameworkCore;
using StudyConfigurationWizard.Infrastructure.MicroPlatform;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.Data.EFCore.Conventions;

namespace NewApplication.Models.Entities
{

    [TableName("config", "Providers")]
    [Index(nameof(Uid), IsUnique = true)]
    public class Provider:EntityBase
    {
        public Provider(Guid uid):this()
        {
            Uid = uid;
        }

        public Provider()
        {

        }

        //public string Name { get; set; }
        //public string Email { get; set; }
        public Guid? ServiceId { get; set; }
        public Guid? UserID { get; set; }
       // public string Phone { get; set; }
        public int ExperienceYears { get; set; }
        public bool isAvailable { get; set; } = false;
        public decimal RatingAverage { get; set; } = 0;
        public string Status { get; set; } = "Pending";
        public virtual ICollection<Booking> BookingU { get; set; }
        public virtual Servicee Servicees { get; set; }
        public virtual User Users { get; set; }
        public virtual ICollection<Ratings> RatingsU { get; set; }
        public virtual ICollection<Notifications> NotificationsU { get; set; }

    }
}
