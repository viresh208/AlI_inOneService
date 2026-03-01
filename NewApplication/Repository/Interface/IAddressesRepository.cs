using NewApplication.Models.Entities;

namespace NewApplication.Repository.Interface
{
    public interface IAddressesRepository
    {
        Task AddressesRepositoryAsync(Addresses addresses, CancellationToken cancellationToken, bool isUpdate = false);
        Task<Addresses> GetAddressDetailsByAddressUid(Guid addressUid, CancellationToken cancellationToken);
    }
}
