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

        // 1. Lấy danh sách câu hỏi theo ID bài thi
        // GET: api/Questions/ByExam/5
        [HttpGet("ByExam/{examId}")]
        public async Task<ActionResult<IEnumerable<Question>>> GetQuestionsByExam(int examId)
        {
            var questions = await _context.Questions
                                          .Where(q => q.ExamId == examId)
                                          .ToListAsync();

            // Lưu ý: Trả về danh sách rỗng [] tốt hơn là lỗi 404 nếu chưa có câu hỏi
            // Nhưng giữ nguyên logic của bạn cũng không sao.
            if (questions == null || !questions.Any())
            {
                // return NotFound("Chưa có câu hỏi nào cho bài thi này.");
                return Ok(new List<Question>()); // Trả về mảng rỗng để Frontend không báo lỗi
            }

            return questions;
        }

        // 2. Thêm câu hỏi mới
        // POST: api/Questions
        [HttpPost]
        public async Task<ActionResult<Question>> PostQuestion(Question question)
        {
            var examExists = await _context.Exams.AnyAsync(e => e.ExamId == question.ExamId);
            if (!examExists)
            {
                return BadRequest("Lỗi: Mã bài thi (ExamId) không tồn tại.");
            }

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetQuestionsByExam", new { examId = question.ExamId }, question);
        }

        // ============================================================
        // 3. [BỔ SUNG QUAN TRỌNG] Cập nhật câu hỏi (PUT)
        // PUT: api/Questions/5
        // ============================================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuestion(int id, Question question)
        {
            // Kiểm tra ID trên URL có khớp với ID trong body không
            if (id != question.QuestionId)
            {
                return BadRequest("ID câu hỏi không khớp.");
            }

            // Báo cho Entity Framework biết đối tượng này đã bị sửa đổi
            _context.Entry(question).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!QuestionExists(id))
                {
                    return NotFound("Không tìm thấy câu hỏi để sửa.");
                }
                else
                {
                    throw;
                }
            }

            return NoContent(); // Trả về 204 OK (Thành công)
        }

        // 4. Xóa câu hỏi
        // DELETE: api/Questions/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null)
            {
                return NotFound();
            }

            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Hàm phụ trợ: Kiểm tra câu hỏi có tồn tại không
        private bool QuestionExists(int id)
        {
            return _context.Questions.Any(e => e.QuestionId == id);
        }
    }
}