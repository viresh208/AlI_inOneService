using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NewApplication.Models.DTO_S.Request;
using NewApplication.Models.enums;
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
    public class BookingController : AnonymousApiBaseController<BookingController>
    {
        private readonly IGenericLogger<BookingController> _logger;
        private readonly ICreateBookingService _createBookingService;
        public BookingController(IGenericLogger<BookingController> logger, ICreateBookingService createBookingService) :base(logger)
        {
            _logger = logger;
            _createBookingService = createBookingService;
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingRequest createBookingRequest,CancellationToken cancellationToken)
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
                var result = await _createBookingService.CreateBookingAsync(createBookingRequest,uid,cancellationToken);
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
        [HttpPost("{bookingUid}/on-the-way")]
        public async Task<IActionResult> OnTheWay(Guid bookingUid,CancellationToken cancellationToken)
        {
            try
            {
                // Guid providerUid = new Guid("BF776C86-ACD1-4059-B8DC-DBE18B252666");//extract from JWT Token
                Guid providerUid = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var result = await _createBookingService.OnTheWayServicesAsync(bookingUid,providerUid,cancellationToken);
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
        [HttpPost("{bookingUid}/start-work-In-Progress")]
        public async Task<IActionResult> StartWorkInProgress(Guid bookingUid,CancellationToken cancellationToken)
        {
            try
            {
                //Guid providerUid = new Guid("BF776C86-ACD1-4059-B8DC-DBE18B252666");//extract from JWT Token
                Guid providerUid = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var result = await _createBookingService.InProgressWorkAsync(bookingUid,providerUid,cancellationToken);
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
        [HttpPost("{bookingUid}/complete")]
        public async Task<IActionResult> Complete(Guid bookingUid,CancellationToken cancellationToken)
        {
            try
            {
                //Guid providerUid = new Guid("BF776C86-ACD1-4059-B8DC-DBE18B252666");//extract from JWT Token
                Guid providerUid = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var result = await _createBookingService.CompletedWrorkAsync(bookingUid,providerUid,cancellationToken);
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
        [HttpPost("{bookingId}/cancelUserBooking")]
        public async Task<IActionResult> CancelUserBooking([FromRoute] Guid bookingId,CancellationToken cancellationToken)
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
                var result = await _createBookingService.CancelUserBookingServiceAsync(bookingId,uid,cancellationToken);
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
        [HttpPost("{bookingUid}/cancelProviderBooking")]
        public async Task<IActionResult> CancelProviderBooking(Guid bookingUid,CancellationToken cancellationToken)
        {
            try
            {
                //Guid providerUid = new Guid("BF776C86-ACD1-4059-B8DC-DBE18B252666");//extract from JWT Token
                Guid providerUid = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var result = await _createBookingService.CancelProviderBookingServiceAsync(bookingUid,providerUid,cancellationToken);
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
        [HttpGet]
        public async Task<IActionResult> MyBookings(CancellationToken cancellationToken)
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
                var result = await _createBookingService.GetMyBookingDetails(uid, cancellationToken);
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
        [HttpPost("{uid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid uid,BookingStatus status,CancellationToken cancellationToken)
        {
            try
            {
                var result = await _createBookingService.UpdateBookedStatusAsync(uid,status,cancellationToken);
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
