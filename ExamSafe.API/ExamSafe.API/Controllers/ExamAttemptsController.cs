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

        // 1. API NHẬN BÀI THI VÀ LƯU (POST)
        // Đường dẫn: POST api/ExamAttempts
        [HttpPost]
        public async Task<ActionResult> SubmitExam(SubmitExamRequest request)
        {
            // --- BƯỚC 1: LƯU THÔNG TIN CHUNG (Vào bảng ExamAttempts) ---
            var attempt = new Examattempt
            {
                ExamId = request.ExamId,
                FullName = request.StudentName,
                Mssv = request.StudentCode,
                TotalScore = (decimal)request.Score,
                StartedAt = request.SubmittedAt.AddMinutes(-60), // Giả định
                SubmittedAt = request.SubmittedAt,
                Status = "SUBMITTED",
                ViolationCount = 0
            };

            _context.Examattempts.Add(attempt);

            // Lưu lần 1 để Database sinh ra cái AttemptId
            await _context.SaveChangesAsync();

            // --- BƯỚC 2: LƯU CHI TIẾT CÂU TRẢ LỜI (Vào bảng StudentAnswers) ---
            // Lấy ID vừa được sinh ra ở trên
            int newAttemptId = attempt.AttemptId;

            // Kiểm tra xem có danh sách câu trả lời gửi lên không
            if (request.Answers != null && request.Answers.Count > 0)
            {
                var answerList = new List<StudentAnswer>();

                foreach (var ans in request.Answers)
                {
                    answerList.Add(new StudentAnswer
                    {
                        AttemptId = newAttemptId, // Gắn vào bài thi vừa tạo
                        QuestionId = ans.QuestionId,
                        SelectedOption = ans.SelectedOption
                    });
                }

                // Lưu danh sách câu trả lời vào Database
                _context.StudentAnswers.AddRange(answerList);
                await _context.SaveChangesAsync(); // Lưu lần 2
            }

            return Ok(new { Message = "Lưu bài thi và chi tiết đáp án thành công!", AttemptId = newAttemptId });
        }

        // 2. API LẤY BẢNG ĐIỂM (Giữ nguyên)
        [HttpGet("ByExam/{examId}")]
        public async Task<ActionResult<IEnumerable<Examattempt>>> GetAttemptsByExam(int examId)
        {
            return await _context.Examattempts
                .Where(a => a.ExamId == examId)
                .OrderByDescending(a => a.TotalScore)
                .ToListAsync();
        }
        // 3. API LẤY CHI TIẾT BÀI LÀM (Để xem lại đúng sai)
        // GET: api/ExamAttempts/Review/10
        [HttpGet("Review/{attemptId}")]
        public async Task<ActionResult> GetReview(int attemptId)
        {
            // Lấy danh sách câu trả lời của sinh viên, KÈM THEO nội dung câu hỏi gốc
            var details = await _context.StudentAnswers
                .Include(sa => sa.Question) // Join sang bảng Question để lấy đề bài
                .Where(sa => sa.AttemptId == attemptId)
                .Select(sa => new
                {
                    QuestionText = sa.Question.Content,
                    OptionA = sa.Question.OptionA,
                    OptionB = sa.Question.OptionB,
                    OptionC = sa.Question.OptionC,
                    OptionD = sa.Question.OptionD,
                    CorrectOption = sa.Question.CorrectOption, // Đáp án đúng
                    SelectedOption = sa.SelectedOption,        // Đáp án sinh viên chọn
                    IsCorrect = sa.SelectedOption == sa.Question.CorrectOption.ToString() // Kiểm tra đúng sai
                })
                .ToListAsync();

            if (details == null || details.Count == 0)
            {
                return NotFound("Không tìm thấy chi tiết bài làm.");
            }

            return Ok(details);
        }
    }
}