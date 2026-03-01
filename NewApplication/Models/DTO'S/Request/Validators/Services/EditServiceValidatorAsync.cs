using FluentValidation;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.Extensions;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Validators;

namespace NewApplication.Models.DTO_S.Request.Validators.Services
{
    public class EditServiceValidatorAsync:BaseServiceValidatorAsync<EditServiceRequest>
    {
        public EditServiceValidatorAsync() 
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

            RuleFor(u => u.Description)
                      .Must(Description => Description.IsValidName().IsValid)
                      .WithErrorCode(ApiResultCode.InvalidInputParameterValues.GetName())
                      .WithMessage(u => u.Description.IsValidName(NameLabel.Description).ErrorMessage)
                      .When(u => string.IsNullOrEmpty(u.Description));
        }
    }
}
