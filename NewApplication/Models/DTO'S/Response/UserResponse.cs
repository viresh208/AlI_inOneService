using NewApplication.Models.DTO_S.Request;

namespace NewApplication.Models.DTO_S.Response
{
    public class UserResponse:EditUserRegistrationRequest
    {
        public Guid Uid { get; set; }
    }
}
