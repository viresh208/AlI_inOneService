using NewApplication.Models.DTO_S.Request;

namespace NewApplication.Models.DTO_S.Response
{
    public class EditProviderResponse:BaseProvidersRequest
    {
        public Guid Uid { get; set; }
    }
}
