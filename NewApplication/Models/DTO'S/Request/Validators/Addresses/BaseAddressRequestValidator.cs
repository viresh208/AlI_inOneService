using FluentValidation;

namespace NewApplication.Models.DTO_S.Request.Validators.Addresses
{
    public class BaseAddressRequestValidator<T>:AbstractValidator<T> where T : BaseAddressesRequest
    {
        public BaseAddressRequestValidator() { }
    }
}
