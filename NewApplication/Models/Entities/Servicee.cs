using StudyConfigurationWizard.Infrastructure.MicroPlatform;

namespace NewApplication.Models.Entities
{
    public class Servicee:EntityBase
    {
        public Servicee(Guid requestedUid) :this()
        { 
          Uid = requestedUid;
        }
        public Servicee()
        {

        }

        public Guid CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal BasePrice { get; set; }
        public bool isActive { get; set; }

       public virtual Categories categories { get; set; }
        public virtual ICollection<Booking> BookingU { get; set; }
        public virtual ICollection<Provider> ProviderU { get; set; }
    }
}
