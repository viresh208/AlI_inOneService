using FluentValidation;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.Extensions;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Validators;

namespace NewApplication.Models.DTO_S.Request.Validators.Users
{
    public class EditUserRequestValidator:UsersRequestvalidators<EditUserRegistrationRequest>
    {
        public EditUserRequestValidator() 
        {

            RuleFor(u => u.Uid)
              .NotEmpty()
              .NotNull()
              .WithApiResultCode(ApiResultCode.InvalidIdentifier);

            RuleFor(u => u.Name)
             .Must(Name => Name.IsValidName().IsValid)
             .WithErrorCode(ApiResultCode.InvalidInputParameterValues.GetName())
             .WithMessage(u => u.Name.IsValidName(NameLabel.Name).ErrorMessage)
             .When(u => string.IsNullOrEmpty(u.Name));

            RuleFor(u => u.Email)
              .Must(Email => Email.IsValidName().IsValid)
              .WithErrorCode(ApiResultCode.InvalidInputParameterValues.GetName())
              .WithMessage(u => u.Email.IsValidName(NameLabel.Email).ErrorMessage)
              .When(u => string.IsNullOrEmpty(u.Email));

            RuleFor(u => u.Phone)
              .Must(Phone => Phone.IsValidName().IsValid)
              .WithErrorCode(ApiResultCode.InvalidInputParameterValues.GetName())
              .WithMessage(u => u.Phone.IsValidName(NameLabel.Phone).ErrorMessage)
              .When(u => string.IsNullOrEmpty(u.Phone));

            //RuleFor(u => u.Role)
            //  .Must(Role => Role.IsValidName().IsValid)
            //  .WithErrorCode(ApiResultCode.InvalidInputParameterValues.GetName())
            //  .WithMessage(u => u.Role.IsValidName(NameLabel.Role).ErrorMessage)
            //  .When(u => string.IsNullOrEmpty(u.Role));

            RuleFor(u => u.PasswordHash)
            .Must(PasswordHash => PasswordHash.IsValidName().IsValid)
            .WithErrorCode(ApiResultCode.InvalidInputParameterValues.GetName())
            .WithMessage(u => u.PasswordHash.IsValidName(NameLabel.PasswordHash).ErrorMessage)
            .When(u => string.IsNullOrEmpty(u.PasswordHash));
        }
    }
}
