using Newtonsoft.Json;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.Extensions;
using System.Text.Json.Serialization;

namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model
{

    public class ApiResult : IApiResult
    {
        private string _message;

        public virtual bool Success => IsSuccess();

        [JsonProperty("resultCode")]
        [JsonPropertyName("resultCode")]
        public ApiResultCode ResultCode { get; set; }

        [JsonProperty("resultCodeName")]
        [JsonPropertyName("resultCodeName")]
        public string ResultCodeName => ResultCode.GetName();

        [JsonProperty("message")]
        [JsonPropertyName("message")]
        public string Message
        {
            get => _message ?? ResultCode.GetDescription() ?? null;
            set => _message = value;
        }
        public ApiResult() : this(ApiResultCode.Success) { }

        public ApiResult(ApiResultCode resultCode)
        {
            ResultCode = resultCode;
        }

        public ApiResult(ApiResultCode resultCode, string message)
        {
            ResultCode = resultCode;
            Message = message;

        }

        private bool IsError()
        {
            if (!IsSuccess())
            {

                return ResultCode != ApiResultCode.None;
            }
            return false;
        }

        public virtual bool IsSuccess()
        {
            return ResultCode == ApiResultCode.Success;
        }

        public static ApiResult GetSuccessResult()
        {
            return new ApiResult(ApiResultCode.Success);
        }

        public static ApiResult CreateFailure(string message)
        {
            return new ApiResult
            {
                Message = message
            };
        }
        public static IApiResult Fail(string message)
        {
            return new ApiResult
            {
                Message = message
            };
        }
    }

}
