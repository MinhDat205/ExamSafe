using ExamSafe.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using ExamSafe.API.Hubs; // <-- Quan trọng: Để nhận diện ExamHub

var builder = WebApplication.CreateBuilder(args);

// ==============================================
// 1. CẤU HÌNH KẾT NỐI DATABASE (MySQL)
// ==============================================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ExamSafeDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// ==============================================
// 2. CẤU HÌNH CORS (CHO PHÉP SIGNALR & MẠNG LAN)
// ==============================================
// Lưu ý: SignalR yêu cầu 'AllowCredentials', nên không được dùng 'AllowAnyOrigin'.
// Ta dùng 'SetIsOriginAllowed(origin => true)' để chấp nhận mọi nguồn (Localhost, IP LAN, v.v...)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.SetIsOriginAllowed(origin => true) // Chấp nhận mọi IP (Laptop, Điện thoại...)
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials(); // Bắt buộc để SignalR hoạt động
        });
});

// ==============================================
// 3. CẤU HÌNH DỊCH VỤ (SERVICES)
// ==============================================
builder.Services.AddControllers()
    .AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles); // Tránh lỗi vòng lặp dữ liệu

builder.Services.AddSignalR(); // <-- Đăng ký dịch vụ SignalR

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ==============================================
// 4. CẤU HÌNH PIPELINE (MIDDLEWARE)
// ==============================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Kích hoạt CORS (Phải đặt trước Auth và MapHub)
app.UseCors("AllowAll");

app.UseAuthorization();

// Định tuyến Controller (API)
app.MapControllers();

// Định tuyến SignalR Hub (Socket)
app.MapHub<ExamHub>("/examHub"); // Đường dẫn sẽ là: http://IP_MAY_BAN:5000/examHub

app.Run();