namespace NewApplication.Models.DTO_S.Request
{
    public class LoginUser
    {
        public string UserName { get; set; } = "";
        public string PasswordHash { get; set; } = "";
    }
}
