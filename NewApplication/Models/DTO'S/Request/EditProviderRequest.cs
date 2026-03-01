using NewApplication.Models.DTO_S.Response;

namespace NewApplication.Models.DTO_S.Request
{
    public class EditProviderRequest: AddminProviderResponse
    {
        public Guid Uid { get; set; }
    }
}
