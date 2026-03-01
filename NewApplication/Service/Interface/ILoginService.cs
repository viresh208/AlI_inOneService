using NewApplication.Models.DTO_S.Request;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;

namespace NewApplication.Service.Interface
{
    public interface ILoginService
    {
        Task<IApiResult> Authentication(LoginRequests loginRequests, CancellationToken cancellationToken);
    }
}
