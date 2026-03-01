using NewApplication.Models.Entities;

namespace NewApplication.Repository.Interface
{
    public interface IUserRegistrationRepository
    {
        Task AddUserRegistrationAsync(User user, CancellationToken cancellationToken, bool isUpdate = false);
        Task<List<User>> GetAllUsersAsync(CancellationToken cancellationToken);
        Task<User> GetUserDetailsByRequestedUid(Guid Uid, CancellationToken cancellationToken);
        Task<User> EditUsersByUid(Guid requestedUid, CancellationToken cancellationToken);
        Task<User> GetUserDetailsByRequestedUserUid(Guid userUid, CancellationToken cancellationToken);
    }
}
