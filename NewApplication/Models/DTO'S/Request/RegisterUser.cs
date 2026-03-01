namespace NewApplication.Models.DTO_S.Request
{
    public class RegisterUser
    {
        public string Name { get; set; } = "";
        public string UserName { get; set; } = "";
        public string Password { get; set; } = "";
      //  public string Role { get; set; } = "Everyone";
        public string Phone { get; set; }
        public string Email { get; set; }
    }
}
