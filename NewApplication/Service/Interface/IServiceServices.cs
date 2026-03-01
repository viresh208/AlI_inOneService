using NewApplication.Models.DTO_S.Request;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;

namespace NewApplication.Service.Interface
{
    public interface IServiceServices
    {
        Task<IApiResult> AddServicesAsync(AddServiceRequest addServiceRequest, CancellationToken cancellationToken);
        Task<IApiResult> EditServiceAsync(EditServiceRequest editServiceRequest, CancellationToken cancellationToken);
        Task<IApiResult> GetAllServicesAsync(CancellationToken cancellationToken);
        Task<IApiResult> GetServicesByUidAsync(Guid requestedUid, CancellationToken cancellationToken);
        Task<IApiResult> GetCategoriesByCategoryUid(Guid categoryUid, CancellationToken cancellationToken);
        Task<IApiResult> DeleteServicesByUidAsync(Guid deleteUid, CancellationToken cancellationToken);
    }
}
