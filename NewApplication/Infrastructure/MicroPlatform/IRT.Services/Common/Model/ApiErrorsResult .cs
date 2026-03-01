using Newtonsoft.Json;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.Extensions;
using System.Text.Json.Serialization;

namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model
{
    public class ApiErrorsResult : IApiResult
    {

        
        // Summary:
        //     Always returns "false".
        public virtual bool Success => !HasErrors();
        
        // Summary:
        //     A list errors.
        [JsonProperty("errors")]
        [JsonPropertyName("errors")]
        public IList<ApiError> Errors { get; set; }
        public ApiErrorsResult()
        {
            Errors = new List<ApiError>();

        }

        public ApiErrorsResult(IList<ApiError> errors)
        {
            Errors = errors;
        }

        //
        // Summary:
        //     Returns "true" if success.
        public bool HasErrors()
        {
            IList<ApiError> errors = Errors;
            if (errors == null)
            {
                return false;
            }

            return errors.Count > 0;
        }

        //
        // Summary:
        //     Add ApiError object to the Errors list.
        //
        public ApiErrorsResult AddError(ApiError error)
        {
            ApiError apiError = Errors.FirstOrDefault((e) => e.ResultCode == error.ResultCode);
            if (apiError == null)
            {
                string prefix = error.ResultCode.GetPrefix();
                if (prefix.HasValue())
                {
                    error.Message = error.Message.StartsWith(prefix) ? error.Message.Trim() : prefix + " " + error.Message.Trim();
                }

                Errors.Add(error);
            }
            else
            {
                string prefix2 = apiError.ResultCode.GetPrefix();
                if (prefix2.HasValue() && error.Message.StartsWith(prefix2))
                {
                    error.Message = error.Message.Replace(prefix2, string.Empty);
                }

                if (!apiError.Message.Contains(error.Message, StringComparison.OrdinalIgnoreCase))
                {
                    apiError.Message = apiError.Message + ", " + error.Message.Trim();
                }
            }

            return this;
        }

        //
        // Summary:
        //     Add a lit of ApiError objects to the Errors list.
        //
        // Parameters:
        //   errors:
        //     System.Collections.Generic.IList1
        public ApiErrorsResult AddErrors(IList<ApiError> errors)
        {
            if (errors != null)
            {
                foreach (ApiError error in errors)
                {
                    AddError(error);
                }

                return this;
            }

            return this;
        }

        //
        // Summary:
        //     Merge two ApiErrorsResult objects.
        //
        public ApiErrorsResult Merge(ApiErrorsResult other)
        {
            if (other != null)
            {
                AddErrors(other.Errors);
            }

            return this;
        }

        public ApiErrorsResult AddError(ApiResultCode apiResultCode, string message)
        {
            return AddError(new ApiError(apiResultCode, message));
        }

    }
}
