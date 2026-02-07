using System.ComponentModel.DataAnnotations.Schema;

namespace BookingApi.Models;

[Table("bookings")] 
public class Booking
{
    [Column("id")]
    [System.ComponentModel.DataAnnotations.Schema.DatabaseGenerated(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Column("service_id")]
    public int ServiceId { get; set; }

    [Column("start_time")]
    public DateTime StartTime { get; set; }

    [Column("end_time")]
    public DateTime EndTime { get; set; }

    [Column("status")]
    public string Status { get; set; } = "PENDING";
}