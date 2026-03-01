using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Validators
{
    public static class NameValidators
    {
        private const string htmlPattern = "<[>]+>";

        private const int Pipe = 124;

        private static readonly Dictionary<NameLabel, string> LableMap = new Dictionary<NameLabel, string>
        {
            {
                NameLabel.Name,
                "Name"
            },
            {
                NameLabel.FirstName,
                "First Name"
            },
            {
                NameLabel.LastName,
                "Last Name"
            },
            {
                NameLabel.DisplayName,
                "Display Name"
            },
            {
                NameLabel.MiddleName,
                "Middle Name"
            },
            {
                NameLabel.Discription,
                "Discription Name"
            },
            {
                NameLabel.State,
                "State Name"
            },
            {
                NameLabel.City,
                "City Name"
            },
            {
                NameLabel.ZipCode,
                "ZipCode"
            },
            {
                NameLabel.Address1,
                "Address1"
            },
            {
                NameLabel.ShipmentAlias,
                "ShipmentAlias"
            }            ,
            {
                NameLabel.ShipmentBlinding,
                "ShipmentBlinding"
            },

        };



        public static ValidationResult IsValidName(this string value, NameLabel label)
        {
            string arg = LableMap[label];
            ValidationResult validationResult = value.IsValidName();
            if (!validationResult.IsValid && !string.IsNullOrWhiteSpace(validationResult.ErrorMessage))
            {
                validationResult.ErrorMessage = string.Format(validationResult.ErrorMessage, arg);
            }
            return validationResult;
        }

        public static ValidationResult IsValidName(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return ValidationResult.Error("{0} must be provided.");
            }

            if (value.Length > 50)
            {
                return ValidationResult.Error("{0} is too long.");
            }

            if (value.Any((ch) => ch == '|'))
            {
                return ValidationResult.Error("Invalid {0}: | char is not allowed");
            }

            return ValidationResult.Success();

        }

        // Sanitize for SQL Injection
        public static string SqlOrXssFilterInput(this string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // Basic SQL Injection prevention
            var sanitizedInput = input.Replace("'", "''");

            // Basic XSS filtering (example: strip < and > characters)
            sanitizedInput = Regex.Replace(sanitizedInput, "<.*?>", string.Empty);

            return sanitizedInput;
        }
    }
}
