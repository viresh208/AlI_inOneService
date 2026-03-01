namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.Extensions
{
    public class PrefixAttribute : Attribute
    {
        public string Prefix { get; private set; }

        public PrefixAttribute()
        {
            Prefix = string.Empty;
        }

        public PrefixAttribute(string prefix)
        {
            Prefix = prefix;
        }
    }
}
