using FluentValidation;

namespace NewApplication.Models.DTO_S.Request.Validators.Users
{
    public class UsersRequestvalidators<T> : AbstractValidator<T> where T : UserRegistrationRequest
    {
        public UsersRequestvalidators()
        {

        }
    }
}
