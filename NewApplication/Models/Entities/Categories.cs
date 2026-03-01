using Microsoft.EntityFrameworkCore;
using StudyConfigurationWizard.Infrastructure.MicroPlatform;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.Data.EFCore.Conventions;

namespace NewApplication.Models.Entities
{
    [TableName("config", "Categories")]
    [Index(nameof(Uid), IsUnique = true)]
    public class Categories:EntityBase
    {
        public Categories(Guid requestedUid):this() 
        {
             Uid = requestedUid;
        }
        public Categories() 
        {
        
        }

        public string Name { get; set; }
        public string IconUrl { get; set; }
        public bool isActive { get; set; }
        public virtual ICollection<Servicee> servicesU { get; set; } = new List<Servicee>();
    }
}
