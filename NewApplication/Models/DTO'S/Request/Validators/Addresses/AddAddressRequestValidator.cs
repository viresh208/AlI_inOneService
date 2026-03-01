using FluentValidation;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.Extensions;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Validators;


namespace NewApplication.Models.DTO_S.Request.Validators.Addresses
{
    public class AddAddressRequestValidator:BaseAddressRequestValidator<AddressesRequest>
    {
        public AddAddressRequestValidator() 
        { 
           
            RuleFor(u => u.AddressLine1)
              .Must(AddressLine1 => AddressLine1.IsValidName().IsValid)
              .WithErrorCode(ApiResultCode.InvalidInputParameterValues.GetName())
              .WithMessage(u => u.AddressLine1.IsValidName(NameLabel.AddressLine1).ErrorMessage)
              .When(u => string.IsNullOrEmpty(u.AddressLine1));

            RuleFor(u => u.AddressLine2)
              .Must(AddressLine2 => AddressLine2.IsValidName().IsValid)
              .WithErrorCode(ApiResultCode.InvalidInputParameterValues.GetName())
              .WithMessage(u => u.AddressLine2.IsValidName(NameLabel.AddressLine2).ErrorMessage)
              .When(u => string.IsNullOrEmpty(u.AddressLine2));

            RuleFor(u => u.City)
              .Must(City => City.IsValidName().IsValid)
              .WithErrorCode(ApiResultCode.InvalidInputParameterValues.GetName())
              .WithMessage(u => u.City.IsValidName(NameLabel.City).ErrorMessage)
              .When(u => string.IsNullOrEmpty(u.City));

            RuleFor(u => u.State)
              .Must(State => State.IsValidName().IsValid)
              .WithErrorCode(ApiResultCode.InvalidInputParameterValues.GetName())
              .WithMessage(u => u.State.IsValidName(NameLabel.State).ErrorMessage)
              .When(u => string.IsNullOrEmpty(u.State));
        }
    }
}
