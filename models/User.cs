namespace BookingApi.Models;

public class User 
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty; // ใช้ชื่อ Password ตามสั่ง [cite: 18]
}