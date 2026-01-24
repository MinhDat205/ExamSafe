using ExamSafe.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamSafe.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExamsController : ControllerBase
    {
        private readonly ExamSafeDbContext _context;

        public ExamsController(ExamSafeDbContext context)
        {
            _context = context;
        }

        // API 1: Lấy danh sách tất cả bài thi
        // GET: api/Exams
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Exam>>> GetExams()
        {
            return await _context.Exams.ToListAsync();
        }

        // API 2: Tạo bài thi mới (Đã nâng cấp: Tự sinh mã 6 số)
        // POST: api/Exams
        [HttpPost]
        public async Task<ActionResult<Exam>> PostExam(Exam exam)
        {
            // 1. Tự động sinh mã 6 số ngẫu nhiên & Kiểm tra trùng lặp
            string randomCode;
            do
            {
                // Sinh số ngẫu nhiên từ 100000 đến 999999
                randomCode = Random.Shared.Next(100000, 999999).ToString();
            }
            while (await _context.Exams.AnyAsync(e => e.ExamCode == randomCode)); // Nếu trùng thì quay lại sinh số khác

            // 2. Gán mã vừa sinh vào bài thi (Thay thế mã người dùng nhập)
            exam.ExamCode = randomCode;

            // 3. Gán thời gian tạo mặc định là hiện tại (nếu thiếu)
            if (exam.CreatedAt == default)
            {
                exam.CreatedAt = DateTime.Now;
            }

            // 4. Lưu vào Database
            _context.Exams.Add(exam);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return BadRequest("Có lỗi xảy ra khi lưu vào Database.");
            }

            return CreatedAtAction("GetExams", new { id = exam.ExamId }, exam);
        }
        // API 3: Tìm bài thi bằng Mã (Dành cho Sinh viên)
        // GET: api/Exams/ByCode/123456
        [HttpGet("ByCode/{code}")]
        public async Task<ActionResult<Exam>> GetExamByCode(string code)
        {
            var exam = await _context.Exams
                .FirstOrDefaultAsync(e => e.ExamCode == code);

            if (exam == null)
            {
                return NotFound(new { Message = "Không tìm thấy mã đề thi này!" });
            }

            return exam;
        }
    }
}