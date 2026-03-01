namespace NewApplication.Models.DTO_S.Response
{
    public class AddminProviderResponse: EditAddminProviderResponse
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string ServiceType { get; set; }
        public string Phone { get; set; }
        public int ExperienceYears { get; set; }
        public bool isAvailable { get; set; } = false;
        public decimal RatingAverage { get; set; } = 0;
        public string Status { get; set; }
    }
}
