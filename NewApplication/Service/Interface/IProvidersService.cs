using NewApplication.Models.DTO_S.Request;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;

namespace NewApplication.Service.Interface
{
    public interface IProvidersService
    {
        Task<IApiResult> AddProvidersAsync(AddProvidersRequest addProvidersRequest,Guid userId, CancellationToken cancellationToken);
        Task<IApiResult> GetAllProviderDetailsByStatusPending(CancellationToken cancellationToken);
        Task<IApiResult> AdminApproveAsync(Guid requestedUid, CancellationToken cancellationToken);
        Task<IApiResult> AdminBlockAsync(Guid requestedUid, CancellationToken cancellationToken);
        Task<IApiResult> UpdateIsAvialableAsync(Guid Uid, bool isAvailable, CancellationToken cancellationToken);
        Task<IApiResult> GetProviderJobsByOnlineMode(Guid providerUid, CancellationToken cancellationToken);
        Task<IApiResult> AcceptJobAsync(Guid bookingUid,
        Guid providerUid,
        CancellationToken cancellationToken);
    }
}
