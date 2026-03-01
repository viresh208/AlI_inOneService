using NewApplication.Models.DTO_S.Request;
using NewApplication.Models.Entities;

namespace NewApplication.Repository.Interface
{
    public interface ILoginRepository
    {
        Task<User> AuthenticationRequest(LoginRequests loginRequest, CancellationToken cancellationToken);
    }
}
