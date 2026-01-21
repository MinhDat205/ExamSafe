using ExamSafe.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

        // API Đăng nhập cho Giáo viên
        // POST: api/Auth/Login
        [HttpPost("Login")]
        public async Task<ActionResult<Teacher>> Login(LoginRequest request)
        {
            // 1. Tìm xem có Email này trong Database không
            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(t => t.Email == request.Email);

            if (teacher == null)
            {
                return NotFound("Email không tồn tại.");
            }

            // 2. Nếu có Email, kiểm tra Mật khẩu
            // (Lưu ý: Thực tế phải mã hóa password, nhưng ở đây ta so sánh trực tiếp cho đơn giản)
            if (teacher.PasswordHash != request.Password)
            {
                return BadRequest("Sai mật khẩu rồi thầy ơi!");
            }

            // 3. Nếu đúng hết -> Trả về thông tin giáo viên
            return Ok(new
            {
                Message = "Đăng nhập thành công!",
                TeacherId = teacher.TeacherId,
                FullName = teacher.FullName,
                Email = teacher.Email
            });
        }

        // API Đăng ký nhanh (Để bạn tạo thêm tài khoản test nếu cần)
        // POST: api/Auth/Register
        [HttpPost("Register")]
        public async Task<ActionResult<Teacher>> Register(Teacher teacher)
        {
            // Kiểm tra trùng email
            if (await _context.Teachers.AnyAsync(t => t.Email == teacher.Email))
            {
                return BadRequest("Email này đã được đăng ký.");
            }

            _context.Teachers.Add(teacher);
            await _context.SaveChangesAsync();

            return Ok(teacher);
        }
    }
}