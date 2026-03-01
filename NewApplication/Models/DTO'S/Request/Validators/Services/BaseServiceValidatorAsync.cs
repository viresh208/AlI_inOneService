using FluentValidation;

namespace NewApplication.Models.DTO_S.Request.Validators.Services
{
    public class BaseServiceValidatorAsync<T>:AbstractValidator<T> where T : BaseServiceRequest
    {
        public BaseServiceValidatorAsync() { }
    }
}
