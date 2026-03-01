using NewApplication.Models.DTO_S.Request;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;

namespace NewApplication.Service.Interface
{
    public interface ICategoriesService
    {
        Task<IApiResult> AddCategoriesAsync(AddCategoriesRequest addCategoriesRequest, CancellationToken cancellationToken);
        Task<IApiResult> GetAllCategoriesAsync(CancellationToken cancellationToken);
        Task<IApiResult> GetCategoriesByUidAsync(Guid requestedUid, CancellationToken cancellationToken);
        Task<IApiResult> DeleteCategoriesByUidAsync(Guid requestedUid, CancellationToken cancellationToken);
        Task<IApiResult> EditCategoriesByUidAsync(EditCategoriesRequest editCategoriesRequest, CancellationToken cancellationToken);
    }
}
