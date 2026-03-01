using NewApplication.Models.Entities;

namespace NewApplication.Repository.Interface
{
    public interface IServiceRepository
    {
        Task AddServiceRepoAsync(Servicee servicee, CancellationToken cancellationToken, bool isUpdate = false);
        Task<Servicee> GetServiceByUid(Guid requestedUid, CancellationToken cancellationToken);
        Task<List<Servicee>> GetAllRepositoryAsync(CancellationToken cancellationToken);
        Task<Servicee> GetServicesByUid(Guid requestedUid, CancellationToken cancellationToken);
        Task<List<Servicee>> GetCategoriesByUid(Guid categoriesUid, CancellationToken cancellationToken);
        Task<Servicee> DeleteServiceByUid(Guid deleteUid, CancellationToken cancellationToken);
      //  Task<List<Servicee>> GetAllServicesDetailsByServuceId(CancellationToken cancellationToken);
        Task<Servicee> GetServicesDetailsByServUid(Guid servicesUid, CancellationToken cancellationToken);
    }
}
