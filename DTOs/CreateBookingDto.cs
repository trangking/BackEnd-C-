namespace BookingApi.DTOs
{
    public class CreateBookingDto
    {
        public int UserId { get; set; }
        public int ServiceId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; } = "PENDING";
    }
}