using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using StudyConfigurationWizard.Infrastructure.Logging;

namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.WebApi.Controllers
{
    public abstract class AnonymousApiBaseController<TController> : ControllerBase, IApiController
    {
        protected IGenericLogger<TController> Logger { get; }
        public IDistributedCache cache { get; set; }

        protected AnonymousApiBaseController(IGenericLogger<TController> logger)
        {
            Logger = logger;
        }
    }

}

public interface IApiController
{
    IDistributedCache cache { get; set; }
}
