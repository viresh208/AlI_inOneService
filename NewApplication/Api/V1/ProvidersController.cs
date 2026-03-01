using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using NewApplication.Models.DTO_S.Request;
using NewApplication.Service;
using NewApplication.Service.Interface;
using StudyConfigurationWizard.Infrastructure.Helpers;
using StudyConfigurationWizard.Infrastructure.Logging;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.WebApi.Controllers;
using System.Net;
using System.Security.Claims;

namespace NewApplication.Api.V1
{
    //[Authorize(Roles = "User")]
    //[Authorize(Roles = "Provider")]
    //[Authorize(Roles = "Admin")]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProvidersController : AnonymousApiBaseController<ProvidersController>
    {
        private readonly IGenericLogger<ProvidersController> _logger;
        private readonly IProvidersService _providersService;
        public ProvidersController(IGenericLogger<ProvidersController> logger, IProvidersService providersService) : base(logger)
        {
            _logger = logger;
            _providersService = providersService;
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> AddProviders([FromBody] AddProvidersRequest providersRequest, CancellationToken cancellationToken)
        {
            try
            {
                var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var result = await _providersService.AddProvidersAsync(providersRequest,userId ,cancellationToken);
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

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllProvidersDetails(CancellationToken cancellationToken)
        {
            try
            {
                var result = await _providersService.GetAllProviderDetailsByStatusPending(cancellationToken);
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

        [Authorize(Roles = "Provider")]
        [HttpPatch]
        public async Task<IActionResult> ProviderOnlineorOfflineAsync([FromBody] Guid Uid,bool isAvailable,CancellationToken cancellationToken)
        {
            try
            {
                var result = await _providersService.UpdateIsAvialableAsync(Uid,isAvailable,cancellationToken);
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

        [Authorize(Roles = "Provider")]
        [HttpGet("{providerUid}")]
        public async Task<IActionResult> ProviderSeeJobsOnlyInOnlineMode(Guid providerUid,CancellationToken cancellationToken)
        {
            try
            {
                var result = await _providersService.GetProviderJobsByOnlineMode(providerUid,cancellationToken);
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

        [Authorize(Roles = "Provider")]
        [HttpPost("jobs/{bookingUid}/accept")]
        public async Task<IActionResult> AcceptJob(Guid bookingUid, CancellationToken cancellationToken)
        {
            try
            {
                //Guid providerUid = new Guid("BF776C86-ACD1-4059-B8DC-DBE18B252666");//extract from JWT Token
                Guid providerUid = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var result = await _providersService.AcceptJobAsync(bookingUid,providerUid,cancellationToken);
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
