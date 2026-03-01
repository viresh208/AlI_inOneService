namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Validators
{
    public enum EmailValidationErrorCode
    {
        EmptyAddress,
        AddressTooLong,
        InvalidDomain,
        InvalidLocalPart,
        InvalidQuotedString,
        InvalidFormat,
        None,
        InvalidLocalPartCharacter,
        InvalidDomainCharacter
    }
}
