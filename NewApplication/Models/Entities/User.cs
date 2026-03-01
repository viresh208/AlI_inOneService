using Microsoft.EntityFrameworkCore;
using StudyConfigurationWizard.Infrastructure.MicroPlatform;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.Data.EFCore.Conventions;

namespace NewApplication.Models.Entities
{
    [TableName("config", "Users")]
    [Index(nameof(Uid), IsUnique = true)]

    public class User:EntityBase
    {
        public User(Guid RequestedUid) : this() //in this manner var user = new User(someGuid); execution order ->  User()  ➜  User(Guid RequestedUid)
        {
            Uid = RequestedUid;
        }

        public User()
        {
        
        }

        public string? UserName { get; set; } = "";
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string? Token { get; set; } = "";
        public string Role { get; set; } = "User";
        public bool IsActive { get; set; }


        public virtual ICollection<Addresses> AddressesU { get; set; }
        public virtual ICollection<Booking> BookingU { get; set; }
        public virtual ICollection<Ratings> RatingsU { get; set; }
        public virtual ICollection<Notifications> NotificationsU { get; set; }
        public virtual ICollection<Provider> ProvidersU { get; set; }
    }
}
