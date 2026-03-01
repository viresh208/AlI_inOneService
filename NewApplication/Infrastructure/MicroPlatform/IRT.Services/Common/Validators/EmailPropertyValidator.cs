

using FluentValidation.Validators;
using System.ComponentModel.DataAnnotations;
using FluentValidation;

namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Validators
{
    public class EmailPropertyValidator<T> : IPropertyValidator<T, string>
    {
        private ValidationResult _validationResult;

        private readonly EmailLabel _emailLabel;

        public string Name => throw new NotImplementedException();

        public EmailPropertyValidator(EmailLabel emailLabel)
        {
            _emailLabel = emailLabel;
            _validationResult = null;

        }

        public string GetDefaultMessageTemplate(string errorCode)
        {
            throw new NotImplementedException();
        }

        public bool IsValid(ValidationContext<T> context, string value)
        {
            if (string.IsNullOrEmpty(value))
                return false;
            _validationResult = value.IsValidEmail(_emailLabel);
            return _validationResult.IsValid;
        }
    }
}
