using StudyConfigurationWizard.Infrastructure.MicroPlatform.Extensions;
using System.Text.RegularExpressions;

namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services
{
    public static class SiteHelper
    {
        public static string RemoveInvalidCharsFromName(string name)
        {
            if (!name.HasValue())
            {
                return null;
            }

            return Regex.Replace(name, "[~`!#$%^&*@;;)(+=<>/\t)\\\\]", "")?.Trim();
        }
    }
}
