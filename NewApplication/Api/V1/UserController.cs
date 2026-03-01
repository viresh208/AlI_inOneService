using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using NewApplication.Models.DTO_S.Request;
using NewApplication.Service;
using NewApplication.Service.Interface;
using StudyConfigurationWizard.Infrastructure.Helpers;
using StudyConfigurationWizard.Infrastructure.Logging;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.WebApi.Controllers;
using System.Net;

namespace NewApplication.Api.V1
{
    [Authorize]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UserController : AnonymousApiBaseController<UserController>
    {
        private readonly IGenericLogger<UserController> _logger;
        private readonly IUserRegistrationService _userRegistrationService;
        private readonly ILoginService _loginService;
        public UserController(IGenericLogger<UserController> logger,
            IUserRegistrationService userRegistrationService,
            ILoginService loginService) : base(logger)
        {
            _logger = logger;
            _userRegistrationService = userRegistrationService;
            _loginService = loginService;
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> UserRegistration([FromBody] UserRegistrationRequest userRegistrationRequest, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _userRegistrationService.AddUsers(userRegistrationRequest, cancellationToken);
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

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequests loginRequest, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _loginService.Authentication(loginRequest, cancellationToken);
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
        public async Task<IActionResult> GetAllUserDetails(CancellationToken cancellationToken)
        {
            try
            {
                var result = await _userRegistrationService.GetAllUsers(cancellationToken);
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

        [Authorize(Roles = "User,Admin")]
        [HttpGet("{Uid}")]
        public async Task<IActionResult> GetUsersByUid([FromRoute] Guid Uid,CancellationToken cancellationToken)
        {
            try
            {
                var result = await _userRegistrationService.GetUserById(Uid, cancellationToken);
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

        [Authorize(Roles = "User")]
        [HttpPut]
        public async Task<IActionResult> EditUserDetails([FromBody] EditUserRegistrationRequest editUserRegistrationRequest,CancellationToken cancellationToken)
        {
            try
            {
                var result = await _userRegistrationService.EditUserRequestedData(editUserRegistrationRequest, cancellationToken);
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
