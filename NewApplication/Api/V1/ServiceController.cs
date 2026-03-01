using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NewApplication.Models.DTO_S.Request;
using NewApplication.Service.Interface;
using StudyConfigurationWizard.Infrastructure.Helpers;
using StudyConfigurationWizard.Infrastructure.Logging;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.WebApi.Controllers;
using System.Net;

namespace NewApplication.Api.V1
{
    [Authorize(Roles = "User,Provider,Admin")]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ServiceController : AnonymousApiBaseController<ServiceController>
    {
        private readonly IGenericLogger<ServiceController> _logger;
        private readonly IServiceServices _serviceServices;
        public ServiceController(IGenericLogger<ServiceController> logger, IServiceServices serviceServices) :base(logger)
        {
            _logger = logger;
            _serviceServices = serviceServices;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllServices(CancellationToken cancellationToken)
        {
            try
            { 
                var result = await _serviceServices.GetAllServicesAsync(cancellationToken);
                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    _logger.LogInformation("AddUsers()  - There is a failure adding new Users. Returning an error response");
                    var apiErrorResult = result as ApiErrorsResult;
                    var errorResponse = GlobalApiErrors.HandleApiErrors(apiErrorResult);
                    if (errorResponse != null)
                    {
                        return errorResponse;
                    }
                    else
                    {
                        return StatusCode((int)HttpStatusCode.BadRequest, result); //400
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogException(ex, $"AddUsers()  for adding a new Users");
                var result = new ApiErrorsResult();
                result.Errors.Add(new ApiError(ApiResultCode.Error));
                return StatusCode((int)HttpStatusCode.InternalServerError, result);

            }
        }

        [HttpGet("{requestedUid}")]
        public async Task<IActionResult> GetServiceDetailsByUid([FromRoute] Guid requestedUid,CancellationToken cancellationToken)
        {
            try
            {
                var result = await _serviceServices.GetServicesByUidAsync(requestedUid,cancellationToken);
                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    _logger.LogInformation("AddUsers()  - There is a failure adding new Users. Returning an error response");
                    var apiErrorResult = result as ApiErrorsResult;
                    var errorResponse = GlobalApiErrors.HandleApiErrors(apiErrorResult);
                    if (errorResponse != null)
                    {
                        return errorResponse;
                    }
                    else
                    {
                        return StatusCode((int)HttpStatusCode.BadRequest, result); //400
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogException(ex, $"AddUsers()  for adding a new Users");
                var result = new ApiErrorsResult();
                result.Errors.Add(new ApiError(ApiResultCode.Error));
                return StatusCode((int)HttpStatusCode.InternalServerError, result);

            }
        }

        [HttpGet("{categoryUid}")]
        public async Task<IActionResult> GetServicesByCategoryUid([FromRoute] Guid categoryUid,CancellationToken cancellationToken)
        {
            try
            {
                var result = await _serviceServices.GetCategoriesByCategoryUid(categoryUid,cancellationToken);
                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    _logger.LogInformation("AddUsers()  - There is a failure adding new Users. Returning an error response");
                    var apiErrorResult = result as ApiErrorsResult;
                    var errorResponse = GlobalApiErrors.HandleApiErrors(apiErrorResult);
                    if (errorResponse != null)
                    {
                        return errorResponse;
                    }
                    else
                    {
                        return StatusCode((int)HttpStatusCode.BadRequest, result); //400
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogException(ex, $"AddUsers()  for adding a new Users");
                var result = new ApiErrorsResult();
                result.Errors.Add(new ApiError(ApiResultCode.Error));
                return StatusCode((int)HttpStatusCode.InternalServerError, result);

            }
        }
    }
}
