namespace StudyConfigurationWizard.Infrastructure.Logging
{
    public interface IGenericLogger<T>
    {
        void LogInformation(string message);
        void LogError(string message, Exception exception = null);

        void LogException(Exception exception, string additionalMessage);
    }
}
