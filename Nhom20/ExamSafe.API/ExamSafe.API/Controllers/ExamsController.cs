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

        // 1. LẤY DANH SÁCH BÀI THI
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Exam>>> GetExams()
        {
            return await _context.Exams.ToListAsync();
        }

        // 2. TÌM BÀI THI THEO MÃ (Cho sinh viên)
        [HttpGet("ByCode/{code}")]
        public async Task<ActionResult<Exam>> GetExamByCode(string code)
        {
            var exam = await _context.Exams.FirstOrDefaultAsync(e => e.ExamCode == code);

            if (exam == null) return NotFound("Không tìm thấy mã đề này.");

            return exam;
        }

        // 3. TẠO BÀI THI MỚI
        [HttpPost]
        public async Task<ActionResult<Exam>> PostExam(Exam exam)
        {
            // Sinh mã đề ngẫu nhiên 6 số
            Random rnd = new Random();
            string code;
            do
            {
                code = rnd.Next(100000, 999999).ToString();
            }
            while (await _context.Exams.AnyAsync(e => e.ExamCode == code)); // Đảm bảo không trùng

            exam.ExamCode = code;
            exam.CreatedAt = DateTime.Now;

            _context.Exams.Add(exam);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetExams", new { id = exam.ExamId }, exam);
        }

        // 4. XÓA BÀI THI (ĐÃ SỬA LỖI QUAN TRỌNG)
        // DELETE: api/Exams/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExam(int id)
        {
            // Bước 1: Tìm bài thi kèm theo toàn bộ dữ liệu liên quan
            var exam = await _context.Exams
                .Include(e => e.Questions)      // Kèm câu hỏi
                .Include(e => e.Examattempts)   // Kèm danh sách sinh viên đã thi
                .FirstOrDefaultAsync(e => e.ExamId == id);

            if (exam == null)
            {
                return NotFound("Không tìm thấy bài thi cần xóa.");
            }

            // Bước 2: Xóa các dữ liệu con trước (Để tránh lỗi Khóa ngoại)

            // A. Xóa chi tiết câu trả lời của sinh viên (StudentAnswers)
            // Lấy danh sách ID các lượt thi của bài này
            var attemptIds = exam.Examattempts.Select(a => a.AttemptId).ToList();
            if (attemptIds.Any())
            {
                var answers = _context.StudentAnswers.Where(sa => attemptIds.Contains(sa.AttemptId));
                _context.StudentAnswers.RemoveRange(answers);
            }

            // B. Xóa danh sách lượt thi (ExamAttempts)
            _context.Examattempts.RemoveRange(exam.Examattempts);

            // C. Xóa danh sách câu hỏi (Questions)
            _context.Questions.RemoveRange(exam.Questions);

            // Bước 3: Cuối cùng mới xóa Bài thi (Exam)
            _context.Exams.Remove(exam);

            // Lưu thay đổi vào Database
            await _context.SaveChangesAsync();

            return NoContent(); // Trả về mã 204 (Thành công)
        }
    }
}