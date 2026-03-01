using FluentValidation;

namespace NewApplication.Models.DTO_S.Request.Validators.Providers
{
    public class BaseProvidersRequestValidator<T>: AbstractValidator<T> where T : BaseProvidersRequest
    {
        public BaseProvidersRequestValidator() { }
    }
}
