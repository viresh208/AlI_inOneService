using FluentValidation.Validators;
using System.Text.RegularExpressions;

namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Validators
{


    public static class EmailValidators
    {
        private const int MaxAsciiValue = 128;
        private const int DoubleQuote = 34;
        private const int Pipe = 124;
        private const string ValidDomainPattern = "^[a-zA-Z]+$";
        private const int MaxEmailLength = 100;
        public static readonly Dictionary<EmailLabel, string> LabelMap = new Dictionary<EmailLabel, string>
        {
            {
                EmailLabel.Email,
                "Email"
            },
            {
                EmailLabel.EmailAddress,
                "Email address"
            },

        };
        public static ValidationResult IsValidEmail(this string email)
        {
            EmailValidationErrorCode emailValidationErrorCode = email.HasValidLength();
            if (emailValidationErrorCode != 0)
            {
                return ValidationResult.Error(emailValidationErrorCode);
            }
            /*if (!EmailValidator.TryValidate(email, allowTopLevelDomains: false, allowInternational: true, out var error) && error.Code != 0)
            {
                return ValidationResult.Error(error.Code);
            }*/
            EmailValidationErrorCode emailValidationErrorCode2 = email.HasAsciiValidCharacters();
            if (emailValidationErrorCode2 != 0)
            {
                return ValidationResult.Error(emailValidationErrorCode2);
            }
            EmailValidationErrorCode emailValidationErrorCode3 = email.HasValidDomain();
            if (emailValidationErrorCode3 != 0)
            {
                return ValidationResult.Error(emailValidationErrorCode3);
            }
            return ValidationResult.Success();
        }
        public static ValidationResult IsValidEmail(this string email, EmailLabel label)
        {
            string arg = LabelMap[label];
            ValidationResult validationResult = email.IsValidEmail();
            if (!validationResult.IsValid && !string.IsNullOrWhiteSpace(validationResult.ErrorMessage))
            {
                validationResult.ErrorMessage = string.Format(validationResult.ErrorMessage, arg);
            }
            return validationResult;
        }
        private static EmailValidationErrorCode HasValidLength(this string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return EmailValidationErrorCode.EmptyAddress;
            }
            if (value.Length > 100)
            {
                return EmailValidationErrorCode.AddressTooLong;
            }
            return EmailValidationErrorCode.None;
        }
        private static EmailValidationErrorCode HasAsciiValidCharacters(this string value)
        {
            if (!value.All((ch) => ch < '\u0080' && ch != '"' && ch != '|'))
            {
                return EmailValidationErrorCode.InvalidLocalPartCharacter;
            }
            return EmailValidationErrorCode.None;
        }
        private static EmailValidationErrorCode HasValidDomain(this string value)
        {
            string text = value.Split(new char[1] { '.' }).LastOrDefault();
            if (string.IsNullOrEmpty(text) || !Regex.IsMatch(text, "^[a-zA-Z]+$"))
            {
                return EmailValidationErrorCode.InvalidDomainCharacter;
            }
            return EmailValidationErrorCode.None;
        }
    }
}
