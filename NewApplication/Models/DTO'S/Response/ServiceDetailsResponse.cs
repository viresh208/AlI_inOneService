using NewApplication.Models.DTO_S.Request;

namespace NewApplication.Models.DTO_S.Response
{
    public class ServiceDetailsResponse:EditServiceRequest
    {
        public virtual CategoriesResponse Categories { get; set; }
    }
}
