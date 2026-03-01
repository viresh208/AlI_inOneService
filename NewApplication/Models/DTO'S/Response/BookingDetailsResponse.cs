using NewApplication.Models.DTO_S.Request.Validators;

namespace NewApplication.Models.DTO_S.Response
{
    public class BookingDetailsResponse: EditBookingRequest
    {
        public virtual UserResponse userResponse { get; set; }
        public virtual ProviderDetailsResponse providerResponse { get; set; }
        public virtual ServiceDetailsResponse serviceResponse { get; set; }
        public virtual AddressDetailsResponse addressResponse { get; set; }

    }
}
