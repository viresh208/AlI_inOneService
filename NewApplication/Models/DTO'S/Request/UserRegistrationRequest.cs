using Microsoft.EntityFrameworkCore.Diagnostics;

namespace NewApplication.Models.DTO_S.Request
{
    public class UserRegistrationRequest
    {
        public string Name { get; set; }
        public string Phone {  get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
    //    public string Role { get; set; }
        public bool IsActive { get; set; }

    }
}
