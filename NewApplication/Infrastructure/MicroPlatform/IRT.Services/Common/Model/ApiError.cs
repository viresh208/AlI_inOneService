using System.Text.Json.Serialization;

namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model
{
    public class ApiError : ApiResult
    {
        [JsonIgnore]
        public override bool Success { get; }

        public ApiError() : base(ApiResultCode.Error) { }

        public ApiError(ApiResultCode resultCode) : base(resultCode) { }

        public ApiError(ApiResultCode resultCode, string message) :
            base(resultCode, message)
        {

        }


    }
}
