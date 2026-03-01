using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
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
    [Authorize(Roles = "User")]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AddressesController : AnonymousApiBaseController<AddressesController>
    {
        private readonly IGenericLogger<AddressesController> _logger;
        private readonly IAddressesService _addressesService;
        public AddressesController(IGenericLogger<AddressesController> logger, IAddressesService addressesService) :base(logger)
        {
            _logger = logger;   
            _addressesService = addressesService;
        }

        [HttpPost]
        public async Task<IActionResult> AddAddressAsync([FromBody] AddressesRequest addressesRequest, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _addressesService.AddressesSericeAsync(addressesRequest, cancellationToken);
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
