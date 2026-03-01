using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NewApplication.Service.Interface;
using StudyConfigurationWizard.Infrastructure.Helpers;
using StudyConfigurationWizard.Infrastructure.Logging;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.WebApi.Controllers;
using System.Net;
using System.Security.Claims;

namespace NewApplication.Api.V1
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : AnonymousApiBaseController<NotificationsController>
    {
        private readonly IGenericLogger<NotificationsController> _logger;
        private readonly INotificationService _notificationService;
        public NotificationsController(IGenericLogger<NotificationsController> logger, INotificationService notificationService) :base(logger)
        {
            _logger = logger;
            _notificationService = notificationService;
        }

        [Authorize(Roles = "User")]
        [HttpGet("user")]
        public async Task<IActionResult> GetAllUserNotifications(CancellationToken cancellationToken)
        {
            try
            {
                // Guid uid = new Guid("577FC9EC-A04B-4707-B74A-182B451DFFD4"); //later extract from JWT token userId as of know hardcode
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null)
                {
                    return Unauthorized("Invalid token");
                }
                Guid uid = Guid.Parse(userIdClaim.Value);
                var result = await _notificationService.GetUserNotifications(uid,cancellationToken);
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
        [HttpGet("provider")]
        public async Task<IActionResult> GetAllProviderNotifications(CancellationToken cancellationToken)
        {
            try
            {
                //Guid providerUid = new Guid("BF776C86-ACD1-4059-B8DC-DBE18B252666");//extract from JWT Token
                Guid providerUid = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var result = await _notificationService.GetProviderNotifications(providerUid, cancellationToken);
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
