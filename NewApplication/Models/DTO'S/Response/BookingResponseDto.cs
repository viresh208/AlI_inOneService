using NewApplication.Models.enums;

namespace NewApplication.Models.DTO_S.Response
{
    public class BookingResponseDto // need to show entire details not Uids
    {
       public Guid Uid { get; set; }
       public DateTime ScheduledDate { get; set; }
       public string TimeSlot { get; set; }
       public decimal TotalAmount { get; set; }
       public string Status { get; set; }
    }
}
