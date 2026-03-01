using System.ComponentModel;
using System.Reflection;

namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.Extensions
{
    public static class EnumExtensions
    {
        public static string GetName(this Enum value)
        {
            return value.ToString(); // By default, return the enum's string representation.
        }
        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? value.ToString();
        }

        public static string GetPrefix<TEnum>(this TEnum _enum)
        {
            return _enum.GetAttribute<PrefixAttribute>()?.Prefix ?? string.Empty;
        }

        public static TAttribute GetAttribute<TAttribute>(this object obj)
        {
            object obj2 = (from x in obj.GetType().GetField(obj.ToString())!.GetCustomAttributes(typeof(TAttribute), inherit: false)
                           select x).FirstOrDefault();
            if (obj2 != null)
            {
                return (TAttribute)obj2;
            }
            return default;

        }
    }
}
