using ExamSafe.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamSafe.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExamAttemptsController : ControllerBase
    {
        private readonly ExamSafeDbContext _context;

        public ExamAttemptsController(ExamSafeDbContext context)
        {
            _context = context;
        }

        // 1. LẤY DANH SÁCH BÀI LÀM
        [HttpGet("ByExam/{examId}")]
        public async Task<ActionResult<IEnumerable<Examattempt>>> GetAttemptsByExam(int examId)
        {
            return await _context.Examattempts
                .Where(a => a.ExamId == examId)
                .OrderByDescending(a => a.TotalScore)
                .ToListAsync();
        }

        // 2. BẮT ĐẦU LÀM BÀI
        [HttpPost("Start")]
        public async Task<ActionResult<Examattempt>> StartExam([FromBody] Examattempt attempt)
        {
            var existingAttempt = await _context.Examattempts
                .FirstOrDefaultAsync(a => a.ExamId == attempt.ExamId && a.Mssv == attempt.Mssv);

            if (existingAttempt != null) return Ok(existingAttempt);

            attempt.StartedAt = DateTime.Now;
            attempt.ViolationCount = 0;
            attempt.TotalScore = 0;

            _context.Examattempts.Add(attempt);
            await _context.SaveChangesAsync();

            return Ok(attempt);
        }

        // 3. NỘP BÀI (ĐÃ SỬA LỖI KHÓA NGOẠI)
        [HttpPost("Submit")]
        public async Task<IActionResult> SubmitExam([FromBody] SubmitExamRequest request)
        {
            var attempt = await _context.Examattempts
                .FirstOrDefaultAsync(a => a.ExamId == request.ExamId && a.Mssv == request.StudentCode);

            if (attempt == null)
            {
                // Fallback: Nếu chưa Start mà đã Submit -> Tạo mới
                attempt = new Examattempt
                {
                    ExamId = request.ExamId,
                    Mssv = request.StudentCode,
                    FullName = request.StudentName,
                    StartedAt = DateTime.Now,
                    ViolationCount = 0
                };
                _context.Examattempts.Add(attempt);

                // [QUAN TRỌNG] Phải Lưu ngay để Database sinh ra AttemptId
                await _context.SaveChangesAsync();
            }

            // Cập nhật thông tin nộp bài
            attempt.SubmittedAt = request.SubmittedAt;
            attempt.TotalScore = (decimal)request.Score;
            attempt.Status = "SUBMITTED";

            // Xử lý đáp án chi tiết
            if (request.Answers != null && request.Answers.Count > 0)
            {
                // Xóa đáp án cũ nếu nộp lại
                var oldAnswers = _context.StudentAnswers.Where(sa => sa.AttemptId == attempt.AttemptId);
                _context.StudentAnswers.RemoveRange(oldAnswers);

                foreach (var ans in request.Answers)
                {
                    _context.StudentAnswers.Add(new StudentAnswer
                    {
                        AttemptId = attempt.AttemptId, // Lúc này ID đã chắc chắn tồn tại
                        QuestionId = ans.QuestionId,
                        SelectedOption = ans.SelectedOption
                    });
                }
            }

            // Lưu lần cuối để cập nhật điểm và đáp án
            await _context.SaveChangesAsync();
            return Ok(attempt);
        }

        // 4. XEM CHI TIẾT
        [HttpGet("Review/{attemptId}")]
        public async Task<IActionResult> GetReview(int attemptId)
        {
            var details = await _context.StudentAnswers
               .Include(sa => sa.Question)
               .Where(sa => sa.AttemptId == attemptId)
               .Select(sa => new
               {
                   QuestionText = sa.Question.Content,
                   OptionA = sa.Question.OptionA,
                   OptionB = sa.Question.OptionB,
                   OptionC = sa.Question.OptionC,
                   OptionD = sa.Question.OptionD,
                   CorrectOption = sa.Question.CorrectOption,
                   SelectedOption = sa.SelectedOption,
                   IsCorrect = sa.SelectedOption == sa.Question.CorrectOption
               })
               .ToListAsync();

            if (details == null || !details.Any()) return NotFound("Chưa có dữ liệu chi tiết.");

            return Ok(details);
        }
    }
}