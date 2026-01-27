using ExamSafe.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace ExamSafe.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ExamSafeDbContext _context;

        public AuthController(ExamSafeDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. API ĐĂNG KÝ (Mới)
        // POST: api/Auth/Register
        // ==========================================
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            // 1. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new { message = "Vui lòng nhập đầy đủ thông tin!" });
            }

            // 2. Kiểm tra Email đã tồn tại chưa
            var existingTeacher = await _context.Teachers
                .FirstOrDefaultAsync(t => t.Email == request.Email);

            if (existingTeacher != null)
            {
                return BadRequest(new { message = "Email này đã được sử dụng!" });
            }

            // 3. Tạo tài khoản mới (MÃ HÓA MẬT KHẨU)
            var newTeacher = new Teacher
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = HashPassword(request.Password), // <-- Mã hóa tại đây
                CreatedAt = DateTime.Now
            };

            _context.Teachers.Add(newTeacher);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đăng ký thành công!" });
        }

        // ==========================================
        // 2. API ĐĂNG NHẬP (Đã cập nhật logic mã hóa)
        // POST: api/Auth/Login
        // ==========================================
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // 1. Mã hóa mật khẩu người dùng nhập vào để so sánh
            string inputHash = HashPassword(request.Password);

            // 2. Tìm trong DB xem có ai khớp Email VÀ khớp Password đã mã hóa không
            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(t => t.Email == request.Email && t.PasswordHash == inputHash);

            if (teacher == null)
            {
                // Trả về lỗi chung chung để bảo mật
                return Unauthorized(new { message = "Sai email hoặc mật khẩu!" });
            }

            // 3. Đăng nhập thành công -> Trả về JSON
            return Ok(new
            {
                message = "Đăng nhập thành công!",
                teacherId = teacher.TeacherId,
                fullName = teacher.FullName,
                email = teacher.Email
            });
        }

        // ==========================================
        // 3. CÁC HÀM PHỤ TRỢ (HELPER)
        // ==========================================

        // Hàm băm mật khẩu (SHA256)
        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                // Chuyển chuỗi thành byte
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Chuyển byte thành chuỗi Hex
                var builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // DTO: Class hứng dữ liệu Đăng ký
        public class RegisterRequest
        {
            public string FullName { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
        }

        // DTO: Class hứng dữ liệu Đăng nhập
        public class LoginRequest
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }
    }
}