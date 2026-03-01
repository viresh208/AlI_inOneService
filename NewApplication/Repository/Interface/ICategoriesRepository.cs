using NewApplication.Models.Entities;

namespace NewApplication.Repository.Interface
{
    public interface ICategoriesRepository
    {
        Task AddCategoriesAsync(Categories categories, CancellationToken cancellationToken, bool isActive = false);
        Task<List<Categories>> GetAllRepositoriesAsync(CancellationToken cancellationToken);
        Task<Categories> GetCategoriesByUidRepositoryAsync(Guid requestedUid, CancellationToken cancellationToken);
        Task<Categories> DeleteCategoriesRepositoryAsync(Guid requestedUid, CancellationToken cancellationToken);
        Task<Categories> GetCategoriesByUidAsync(Guid requestedUid, CancellationToken cancellationToken);
    }
}
