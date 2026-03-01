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
using System.Security.Claims;

namespace NewApplication.Api.V1
{
    //[Authorize(Roles = "User")]
    [Route("api/[controller]")]
    [ApiController]
    public class RateBookingController : AnonymousApiBaseController<RateBookingController>
    {
        private readonly IGenericLogger<RateBookingController> _logger;
        private readonly IRatingServices _ratingServices;
        public RateBookingController(IGenericLogger<RateBookingController> logger, IRatingServices ratingServices) :base(logger) 
        {
            _logger = logger;
            _ratingServices = ratingServices;
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> RatingUser([FromBody] CreateRatingRequest createRatingRequest,CancellationToken cancellationToken)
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
                var result = await _ratingServices.RatingUserAsync(uid,createRatingRequest,cancellationToken);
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
