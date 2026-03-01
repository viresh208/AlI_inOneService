namespace NewApplication.Models.DTO_S.Request
{
    public class CreateRatingRequest
    {
        public Guid BookingId { get; set; }
        public int Score { get; set; }        // 1–5
        public string Comment { get; set; }
    }
}
