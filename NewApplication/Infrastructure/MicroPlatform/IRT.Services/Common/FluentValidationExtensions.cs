using FluentValidation;
using FluentValidation.Results;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.Extensions;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Validators;
using ValidationResult = FluentValidation.Results.ValidationResult;

namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common
{
    public static class FluentValidationExtensions
    {
        public static IApiResult ConvertToApiResult(this ValidationResult validationResult)
        {

            if (validationResult != null && validationResult.Errors?.Count > 0)
            {
                return new ApiErrorsResult(validationResult.Errors.ConvertToApiErrorList());
            }

            return Model.ApiResult.GetSuccessResult();
        }

        public static IList<ApiError> ConvertToApiErrorList(this IList<ValidationFailure> validationErrors)
        {
            ApiErrorsResult apiErrorsResult = new ApiErrorsResult();
            if (validationErrors != null && validationErrors.Count > 0)
            {
                foreach (var error in validationErrors)
                {
                    if (Enum.TryParse<ApiResultCode>(error.ErrorCode, out var result))
                    {
                        apiErrorsResult.AddError(new ApiError(result, error.ErrorMessage));
                    }
                    else
                    {
                        apiErrorsResult.AddError(new ApiError(ApiResultCode.Error, error.ErrorMessage));
                    }


                }

            }
            return apiErrorsResult.Errors;


        }
        public static IRuleBuilderOptions<T, TProperty> WithApiResultCode<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule, ApiResultCode apiResultCode)
        {
            return rule.WithErrorCode(apiResultCode.GetName()).WithMessage(apiResultCode.GetDescription());
        }
        public static IRuleBuilderOptions<T, string> WithEmailValidator<T>(this IRuleBuilder<T, string> ruleBuilder, EmailLabel emailLabel)
        {
            var validator = new StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Validators.EmailPropertyValidator<T>(emailLabel);
            return ruleBuilder.SetValidator(validator);
        }
    }

}
