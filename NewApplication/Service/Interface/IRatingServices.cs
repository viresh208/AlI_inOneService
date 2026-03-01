using NewApplication.Models.DTO_S.Request;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;

namespace NewApplication.Service.Interface
{
    public interface IRatingServices
    {
        Task<IApiResult> RatingUserAsync(Guid userId, CreateRatingRequest createRatingRequest, CancellationToken cancellationToken);
    }
}
