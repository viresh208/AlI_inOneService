using StudyConfigurationWizard.Infrastructure.ApiResult;

namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model
{
    public interface IApiResult
    {
        //Return true if success else false
        bool Success { get; }

    }
}
