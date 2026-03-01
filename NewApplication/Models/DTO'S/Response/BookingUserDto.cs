namespace NewApplication.Models.DTO_S.Response
{
    public class BookingUserDto
    {
        public string UserName { get; set; } = "";
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
    }
}
