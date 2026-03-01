namespace NewApplication.Models.DTO_S.Response
{
    public class ProviderAvailableJobDto
    {
        public Guid BookingUid { get; set; }

        public string ServiceName { get; set; }

        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }

        public string AddressLine1 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public int Pincode { get; set; }

        public DateTime ScheduledDate { get; set; }
        public string TimeSlot { get; set; }

        public decimal Amount { get; set; }

        public string StatusText { get; set; } // "New Job"
    }
}
