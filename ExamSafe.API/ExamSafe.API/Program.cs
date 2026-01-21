using ExamSafe.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// 1. Đăng ký kết nối MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ExamSafeDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// ===> THÊM ĐOẠN NÀY ĐỂ MỞ KHÓA CORS <===
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()   // Cho phép mọi nơi truy cập
                   .AllowAnyMethod()   // Cho phép mọi lệnh (GET, POST...)
                   .AllowAnyHeader();  // Cho phép mọi tiêu đề
        });
});
// =========================================

builder.Services.AddControllers()
    .AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ===> KÍCH HOẠT CORS (Đặt trước Authorization) <===
app.UseCors("AllowAll");
// ==================================================

app.UseAuthorization();

app.MapControllers();

app.Run();