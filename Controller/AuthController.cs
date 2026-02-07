using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookingApi.Data;
using BookingApi.Models;
using BookingApi.DTOs;

namespace BookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApiDbContext _context;


        public AuthController(ApiDbContext context)
        {
            _context = context;
        }

        private string GenerateJwtToken(User user)
        {
            // ตัวอย่างง่าย ๆ (ไม่ปลอดภัยสำหรับ production)
            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var key = System.Text.Encoding.ASCII.GetBytes("THIS_IS_A_SUPER_SECRET_KEY_1234567890!!");
            var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new[]
                {
                    new System.Security.Claims.Claim("id", user.Id.ToString()),
                    new System.Security.Claims.Claim("username", user.Username),
                    new System.Security.Claims.Claim("email", user.Email)
                }),
                Expires = DateTime.UtcNow.AddHours(12),
                SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                    new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
                    Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] BookingApi.DTOs.LoginDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Username) && string.IsNullOrEmpty(dto.Password))
            {
                return BadRequest(new { message = "กรุณากรอกข้อมูลให้ครบถ้วน" });
            }

            // login ได้ทั้ง username หรือ email
            var user = await _context.users.FirstOrDefaultAsync(u => u.Username == dto.Username || u.Email == dto.Username);
            if (user == null)
            {
                return Unauthorized(new { message = "ไม่พบผู้ใช้งานนี้" });
            }

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);
            if (!isPasswordValid)
            {
                return Unauthorized(new { message = "รหัสผ่านไม่ถูกต้อง" });
            }

            var token = GenerateJwtToken(user);
            var response = new BookingApi.DTOs.LoginResponseDto
            {
                Token = token,
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Username = user.Username
            };
            return Ok(response);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {

            if (dto == null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Password))
            {
                return BadRequest(new { message = "กรุณากรอกข้อมูลให้ครบถ้วน" });
            }


            var userExists = await _context.users.AnyAsync(u => u.Username == dto.Username);
            if (userExists)
            {
                return Conflict(new { message = "Username นี้ถูกใช้งานแล้ว" });
            }


            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);


            var newUser = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Username = dto.Username,
                Password = hashedPassword
            };


            try
            {
                _context.users.Add(newUser);
                await _context.SaveChangesAsync();
                return Ok(new { message = "สมัครสมาชิกสำเร็จ" });
            }
            catch (System.Exception)
            {
                return StatusCode(500, new { message = "เกิดข้อผิดพลาดในการบันทึกข้อมูล" });
            }
        }
    }
}