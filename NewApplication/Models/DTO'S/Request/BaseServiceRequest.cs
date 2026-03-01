namespace NewApplication.Models.DTO_S.Request
{
    public class BaseServiceRequest
    {
        public Guid CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal BasePrice {  get; set; }
        public bool isActive { get; set; }
    }
}
