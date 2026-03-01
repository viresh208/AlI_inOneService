namespace NewApplication.Models.enums
{
    public enum BookingStatus
    {
        CREATED = 0,
        ASSIGNED = 1,
        ON_THE_WAY = 2,
        IN_PROGRESS = 3,
        COMPLETED = 4,
        CANCELLED = 5
    }

    public enum PaymentStatus
    {
        PENDING = 0,
        PAID = 1,
        FAILED = 2,
        REFUNDED = 3
    }
}
