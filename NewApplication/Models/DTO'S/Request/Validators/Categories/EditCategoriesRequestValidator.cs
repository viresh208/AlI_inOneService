using FluentValidation;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.Extensions;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Validators;

namespace NewApplication.Models.DTO_S.Request.Validators.Categories
{
    public class EditCategoriesRequestValidator:BaseCategoriesRequestValidator<EditCategoriesRequest>
    {
        public EditCategoriesRequestValidator() 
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

            RuleFor(u => u.IconUrl)
              .Must(IconUrl => IconUrl.IsValidName().IsValid)
              .WithErrorCode(ApiResultCode.InvalidInputParameterValues.GetName())
              .WithMessage(u => u.IconUrl.IsValidName(NameLabel.IconUrl).ErrorMessage)
              .When(u => string.IsNullOrEmpty(u.IconUrl));
        }
    }
}
