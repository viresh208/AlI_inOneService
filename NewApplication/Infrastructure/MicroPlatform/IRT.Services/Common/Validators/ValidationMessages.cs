using System.Text.RegularExpressions;

namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Validators
{
    public class ValidationMessages
    {
        public const string EmptyAddress = "{0} must be provided.";

        public static readonly Dictionary<EmailValidationErrorCode, string> EmailErrorMessages = new()
    {
        { EmailValidationErrorCode.EmptyAddress, "The email address is required." },
        { EmailValidationErrorCode.AddressTooLong, "The email address is too long." },
        { EmailValidationErrorCode.InvalidDomain, "The domain part of the email is invalid." },
        { EmailValidationErrorCode.InvalidLocalPart, "The local part of the email is invalid." },
        { EmailValidationErrorCode.InvalidQuotedString, "The email contains an invalid quoted string." },
        { EmailValidationErrorCode.InvalidFormat, "The email address format is invalid." }
    };


        private static bool IsValidLocalPart(string localPart)
        {
            // RFC 5322 simplified local part regex
            var localPartRegex = new Regex(@"^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+$");
            return localPartRegex.IsMatch(localPart);
        }

        private static bool IsValidDomain(string domain)
        {
            // Domain regex (simplified)
            var domainRegex = new Regex(@"^[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
            return domainRegex.IsMatch(domain);
        }

        private static bool IsValidQuotedString(string quotedString)
        {
            // Quoted string regex
            var quotedStringRegex = new Regex("^\"(?:\\\\.|[^\\\\\"])*\"$");
            return quotedStringRegex.IsMatch(quotedString);
        }
    }
}
