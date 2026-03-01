using Microsoft.EntityFrameworkCore;
using NewApplication.Models.enums;
using StudyConfigurationWizard.Infrastructure.MicroPlatform;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.Data.EFCore.Conventions;

namespace NewApplication.Models.Entities
{
    [TableName("config", "Notifications")]
    [Index(nameof(Uid), IsUnique = true)]
    public class Notifications:EntityBase
    {
        public Notifications(Guid notficationUid):this() 
        { 
          Uid = notficationUid;
        }

        public Notifications() { }

        public Guid? UserId { get; set; }
        public Guid? ProviderId { get; set; }
        public Guid? BookingId { get; set; }

        public string Title { get; set; }
        public string Message { get; set; }

        public NotificationType Type { get; set; }
        public bool IsRead { get; set; }

        public virtual User users { get; set; }
        public virtual Provider providers {  get; set; }
        public virtual Booking bookings { get; set; }
    }
}
