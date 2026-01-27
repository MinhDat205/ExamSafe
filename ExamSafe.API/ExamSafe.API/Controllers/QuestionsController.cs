using ExamSafe.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamSafe.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionsController : ControllerBase
    {
        private readonly ExamSafeDbContext _context;

        public QuestionsController(ExamSafeDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // 1. LẤY DANH SÁCH CÂU HỎI (Hỗ trợ cả GV và SV)
        // GET: api/Questions/ByExam/5?studentCode=K123 (Cho SV)
        // GET: api/Questions/ByExam/5 (Cho GV)
        // ============================================================
        [HttpGet("ByExam/{examId}")]
        public async Task<ActionResult<IEnumerable<Question>>> GetQuestionsByExam(int examId, [FromQuery] string? studentCode = null)
        {
            // 1. Kiểm tra đề thi tồn tại
            var examExists = await _context.Exams.AnyAsync(e => e.ExamId == examId);
            if (!examExists) return NotFound("Đề thi không tồn tại.");

            // 2. LOGIC PHÂN QUYỀN
            if (!string.IsNullOrEmpty(studentCode))
            {
                // --- TRƯỜNG HỢP LÀ SINH VIÊN (CÓ MSSV) ---
                var attempt = await _context.Examattempts
                    .FirstOrDefaultAsync(a => a.ExamId == examId && a.Mssv == studentCode);

                if (attempt == null)
                {
                    return BadRequest("Bạn chưa đăng ký tham gia kỳ thi này.");
                }

                // Bảo mật: Chỉ cho phép lấy đề khi đã được duyệt (DOING)
                if (attempt.Status == "WAITING" || attempt.Status == "WAITING_APPROVAL")
                {
                    return StatusCode(403, "Bạn chưa được giám thị duyệt vào làm bài.");
                }
            }
            // --- TRƯỜNG HỢP LÀ GIÁO VIÊN (KHÔNG MSSV) ---
            // (Cho phép đi thẳng xuống dưới để lấy dữ liệu)

            // 3. TRẢ DỮ LIỆU
            var questions = await _context.Questions
                .Where(q => q.ExamId == examId)
                .ToListAsync();

            return Ok(questions);
        }

        // ============================================================
        // 2. CÁC API CRUD (THÊM/SỬA/XÓA) - Dùng DTO để tránh lỗi
        // ============================================================

        // Thêm câu hỏi
        [HttpPost]
        public async Task<ActionResult<Question>> PostQuestion([FromBody] QuestionDto request)
        {
            if (request == null) return BadRequest();

            // Kiểm tra ExamId
            var examExists = await _context.Exams.AnyAsync(e => e.ExamId == request.ExamId);
            if (!examExists) return BadRequest("Mã đề thi không tồn tại.");

            var question = new Question
            {
                ExamId = request.ExamId,
                Content = request.Content,
                OptionA = request.OptionA,
                OptionB = request.OptionB,
                OptionC = request.OptionC,
                OptionD = request.OptionD,
                CorrectOption = request.CorrectOption
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetQuestionsByExam", new { examId = question.ExamId }, question);
        }

        // Cập nhật câu hỏi
        [HttpPut("{id}")]
        public async Task<IActionResult> PutQuestion(int id, [FromBody] QuestionDto request)
        {
            if (id != request.QuestionId) return BadRequest("ID không khớp.");

            var question = await _context.Questions.FindAsync(id);
            if (question == null) return NotFound("Không tìm thấy câu hỏi.");

            // Cập nhật giá trị
            question.Content = request.Content;
            question.OptionA = request.OptionA;
            question.OptionB = request.OptionB;
            question.OptionC = request.OptionC;
            question.OptionD = request.OptionD;
            question.CorrectOption = request.CorrectOption;

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Cập nhật thành công!" });
        }

        // Xóa câu hỏi
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null) return NotFound();

            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đã xóa câu hỏi." });
        }
    }

    // DTO Class (Đặt trong cùng file hoặc tách riêng đều được)
    public class QuestionDto
    {
        public int? QuestionId { get; set; }
        public int ExamId { get; set; }
        public string Content { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectOption { get; set; }
    }
}