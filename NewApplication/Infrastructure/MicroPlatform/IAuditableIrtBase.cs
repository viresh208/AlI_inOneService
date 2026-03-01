namespace StudyConfigurationWizard.Infrastructure.MicroPlatform
{
    public interface IAuditableIrtBase
    {
        string UpdateUser { get; set; }

        DateTime UpdateDate { get; set; }
    }
}
