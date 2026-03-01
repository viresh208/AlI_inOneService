using NewApplication.Models.DTO_S.Request;
using NewApplication.Models.Entities;

namespace NewApplication.Models.DTO_S.Response
{
    public class ProviderDetailsResponse: EditProviderRequest
    {
        public virtual Servicee Services { get; set; }
    }
}
