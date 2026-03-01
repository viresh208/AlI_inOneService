namespace NewApplication.Models.DTO_S.Request
{
    public class BaseBookingRequest
    {
        public Guid ServiceId { get; set; }
        public Guid AddressId { get; set; }
        public DateTime ScheduledDate { get; set; }
        public string TimeSlot { get; set; }
    }
}
