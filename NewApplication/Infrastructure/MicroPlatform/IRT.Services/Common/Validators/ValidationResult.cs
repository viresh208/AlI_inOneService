namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Validators
{
    public class ValidationResult
    {
        public bool IsValid { get; set; }

        public string ErrorMessage { get; set; }

        protected ValidationResult(bool isValid, string errorMessage)
        {
            IsValid = isValid;
            ErrorMessage = errorMessage;
        }

        public static ValidationResult Success()
        {
            return new ValidationResult(isValid: true, null);
        }

        public static ValidationResult Error(string errorMessage)
        {
            return new ValidationResult(isValid: false, errorMessage);
        }

        public static ValidationResult Error(EmailValidationErrorCode errorCode)
        {
            ValidationMessages.EmailErrorMessages.TryGetValue(errorCode, out var value);
            return Error(value);
        }
    }
}
