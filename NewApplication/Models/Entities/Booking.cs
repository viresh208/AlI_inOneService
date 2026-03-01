using Castle.Components.DictionaryAdapter;
using Microsoft.EntityFrameworkCore;
using NewApplication.Models.enums;
using StudyConfigurationWizard.Infrastructure.MicroPlatform;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.Data.EFCore.Conventions;

namespace NewApplication.Models.Entities
{
    [TableName("config", "Bookings")]
    [Index(nameof(Uid), IsUnique = true)]

    public class Booking:EntityBase
    {
        public Booking(Guid bookingUid):this()
        {
            Uid = bookingUid;
        }

        public Booking() { }

        public Guid UserId { get; set; }
        public Guid ServiceId { get; set; }
        public Guid AddressId { get; set; }
        public Guid? ProviderId { get; set; }
        public DateTime ScheduledDate { get; set; }
        public BookingStatus Status {  get; set; }
        public decimal TotalAmount { get; set; }
        public PaymentStatus IsPaid { get; set; }
        public string TimeSlot { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual User Users { get; set; }
        public virtual Servicee Servicees { get; set; }
        public virtual Addresses Addressess { get; set; }
        public virtual Provider Providers { get; set; }

        public virtual ICollection<Ratings> RatingsU { get; set; }
        public virtual ICollection<Notifications> NotificationsU { get; set; }
    }
}
