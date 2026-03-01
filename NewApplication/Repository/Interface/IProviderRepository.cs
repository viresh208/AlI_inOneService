using NewApplication.Models.Entities;

namespace NewApplication.Repository.Interface
{
    public interface IProviderRepository
    {
        Task AddProviderRepository(Provider provider, CancellationToken cancellationToken, bool IsActive = false);
        Task<List<Provider>> GetAllProviderDetails(CancellationToken cancellationToken);
        Task<Provider> AdminApproveRepositoryAsync(Guid requestedUid, CancellationToken cancellationToken);
        Task<Provider> AdminBlockRepositoryAsync(Guid requestedUid, CancellationToken cancellationToken);
        Task<Provider> UpdateIsAvialableRepositoryAsync(Guid Uid, bool isAvailbale, CancellationToken cancellationToken);
        Task<Provider> GetOnlineProvidersByUid(Guid providersUid, CancellationToken cancellationToken);
        Task<Provider> GetByUidAsync(Guid providerUid, CancellationToken cancellationToken);
        Task<Provider> GetRatingsByUidAsync(Guid providerUid, CancellationToken cancellationToken);
        Task SaveRatingChangesAsync(CancellationToken cancellationToken);
        Task<Provider> GetProviderDetailsResponseByuserUid(Guid userId, CancellationToken cancellationToken);
    }
}
