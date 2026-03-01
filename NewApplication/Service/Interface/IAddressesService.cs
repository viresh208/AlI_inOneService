using NewApplication.Models.DTO_S.Request;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;

namespace NewApplication.Service.Interface
{
    public interface IAddressesService
    {
        Task<IApiResult> AddressesSericeAsync(AddressesRequest addressesRequest, CancellationToken cancellationToken);
    }
}
