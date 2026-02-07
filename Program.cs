using BookingApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. ตั้งค่า Connection String
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApiDbContext>(options =>
    options.UseNpgsql(connectionString));


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowNextJS", policy =>
    {
        policy.WithOrigins("http://localhost:3000") 
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 3. ⚠️ ลำดับ Middleware ต้องเป็นแบบนี้เท่านั้น!
app.UseHttpsRedirection();

// วาง UseCors ไว้ก่อน UseAuthorization และใส่ชื่อ Policy ให้ตรงกัน
app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());// หรือใช้ UseCors(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()) ถ้าขี้เกียจตั้งชื่อ

app.UseAuthorization();

app.MapControllers();

app.Run();