using Microsoft.EntityFrameworkCore;
using StudyConfigurationWizard.Infrastructure.MicroPlatform;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.Data.EFCore.Conventions;

namespace NewApplication.Models.Entities
{
    [TableName("config", "Addresses")]
    [Index(nameof(Uid), IsUnique = true)]
    public class Addresses:EntityBase
    {
        public Addresses(Guid AddressUid) : this()
        {
            Uid = AddressUid;
        }

        public Addresses()
        { }
        public Guid UserId { get; set; }
        public string Title { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public int Pincode { get; set; }

        public virtual User Users { get; set; }
        public virtual ICollection<Booking> BookingU { get; set; }

    }
}
