using System.ComponentModel;

namespace StudyConfigurationWizard.Infrastructure.ApiResult
{
    public enum ApiResultCode
    {
        [Description("An error occurred while processing the request please contact Admin")]
        Error = 2,
        InvalidInputParameterValues = 4,
		InvalidRequest = 8,
		InvalidIdentifier = 16
	}
}
