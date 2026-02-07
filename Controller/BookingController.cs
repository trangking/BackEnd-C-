using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookingApi.Data;
using BookingApi.Models;
using Npgsql;

namespace BookingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingController : ControllerBase
{
    private readonly ApiDbContext _context;

    public BookingController(ApiDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] BookingApi.DTOs.CreateBookingDto dto)
    {
        try
        {
            var booking = new Booking
            {
                UserId = dto.UserId,
                ServiceId = dto.ServiceId,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Status = dto.Status
            };
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return Ok(new { message = "จองเรียบร้อยแล้ว!", booking });
        }
        catch (DbUpdateException ex)
        {
            if (ex.InnerException is PostgresException pgEx && pgEx.SqlState == "23P01")
            {
                return Conflict(new { message = "ช่วงเวลานี้ถูกจองไปแล้ว กรุณาเลือกเวลาใหม่" });
            }

            return StatusCode(500, new { message = "เกิดข้อผิดพลาดภายในเซิร์ฟเวอร์", detail = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Booking>>> GetBookings()
    {
        return await _context.Bookings.ToListAsync();
    }
}