using Microsoft.AspNetCore.Mvc;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using System.Net;

namespace StudyConfigurationWizard.Infrastructure.Helpers
{
    public static class GlobalApiErrors
    {
        public static IActionResult HandleApiErrors(ApiErrorsResult result)
        {
            if (result?.Errors?.Any() == true)
            {
                var apiError = result.Errors[0];
                if (apiError.ResultCode == ApiResultCode.Error)
                {
                    return new ObjectResult(result)
                    {
                        StatusCode = (int)HttpStatusCode.Unauthorized
                    };
                }

                return new ObjectResult(result)
                {
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }
            return null;
        }
    }
}
