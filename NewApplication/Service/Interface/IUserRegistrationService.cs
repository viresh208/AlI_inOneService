using NewApplication.Models.DTO_S.Request;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;

namespace NewApplication.Service.Interface
{
    public interface IUserRegistrationService
    {
        Task<IApiResult> AddUsers(UserRegistrationRequest userRegistrationRequest, CancellationToken cancellationToken);
        Task<IApiResult> GetAllUsers(CancellationToken cancellationToken);
        Task<IApiResult> GetUserById(Guid Uid, CancellationToken cancellationToken);
        Task<IApiResult> EditUserRequestedData(EditUserRegistrationRequest editUserRegistrationRequest, CancellationToken cancellationToken);
    }
}