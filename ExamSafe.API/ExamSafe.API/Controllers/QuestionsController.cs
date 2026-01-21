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

            if (questions == null || !questions.Any())
            {
                return NotFound("Chưa có câu hỏi nào cho bài thi này.");
            }

            return questions;
        }

        // 2. Thêm câu hỏi mới
        // POST: api/Questions
        [HttpPost]
        public async Task<ActionResult<Question>> PostQuestion(Question question)
        {
            // Kiểm tra: Bài thi có tồn tại không?
            var examExists = await _context.Exams.AnyAsync(e => e.ExamId == question.ExamId);
            if (!examExists)
            {
                return BadRequest("Lỗi: Mã bài thi (ExamId) không tồn tại.");
            }

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetQuestionsByExam", new { examId = question.ExamId }, question);
        }

        // 3. Xóa câu hỏi (nếu nhập sai)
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
    }
}