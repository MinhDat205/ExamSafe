using ExamSafe.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using ExamSafe.API.Hubs;

namespace ExamSafe.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExamAttemptsController : ControllerBase
    {
        private readonly ExamSafeDbContext _context;
        private readonly IHubContext<ExamHub> _hubContext;

        public ExamAttemptsController(ExamSafeDbContext context, IHubContext<ExamHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        // ==========================================
        // 1. API DUYỆT SINH VIÊN
        // ==========================================
        [HttpPost("Approve")]
        public async Task<IActionResult> ApproveStudent([FromBody] ExamActionDto request)
        {
            if (request == null || request.ExamId <= 0 || string.IsNullOrEmpty(request.Mssv))
                return BadRequest("Dữ liệu không hợp lệ.");

            string normalizedCode = request.Mssv.Trim().ToUpper();

            var attempt = await _context.Examattempts
                .FirstOrDefaultAsync(a => a.ExamId == request.ExamId && a.Mssv == normalizedCode);

            if (attempt == null) return NotFound(new { Message = "Không tìm thấy sinh viên." });

            attempt.Status = "DOING";
            await _context.SaveChangesAsync();

            await _hubContext.Clients.Group($"User_{request.ExamId}_{normalizedCode}").SendAsync("YouAreApproved");
            await _hubContext.Clients.Group(request.ExamId.ToString()).SendAsync("StudentMovedToDoing", normalizedCode);

            return Ok(new { Message = "Approved", Status = "DOING" });
        }

        // ==========================================
        // 2. API VÀO PHÒNG CHỜ
        // ==========================================
        [HttpPost("JoinLobby")]
        public async Task<IActionResult> JoinLobby([FromBody] ExamActionDto request)
        {
            if (request == null || request.ExamId <= 0 || string.IsNullOrEmpty(request.Mssv))
                return BadRequest(new { Message = "Dữ liệu thiếu ExamId hoặc MSSV" });

            string normalizedCode = request.Mssv.Trim().ToUpper();

            var existing = await _context.Examattempts
                .FirstOrDefaultAsync(a => a.ExamId == request.ExamId && a.Mssv == normalizedCode);

            if (existing != null)
                return Ok(new { Status = existing.Status, AttemptId = existing.AttemptId });

            var exam = await _context.Exams.FindAsync(request.ExamId);
            if (exam == null) return NotFound(new { Message = "Không tìm thấy đề thi." });

            // [SỬA LỖI 2] Bỏ '?? false' vì IsQueueEnabled là bool (không null)
            string initialStatus = (exam.IsQueueEnabled) ? "WAITING" : "DOING";

            var attempt = new Examattempt
            {
                ExamId = request.ExamId,
                Mssv = normalizedCode,
                FullName = request.FullName ?? "Sinh viên",
                StartedAt = DateTime.Now,
                Status = initialStatus,
                ViolationCount = 0,
                TotalScore = 0
            };

            _context.Examattempts.Add(attempt);
            await _context.SaveChangesAsync();

            if (initialStatus == "WAITING")
            {
                await _hubContext.Clients.Group(request.ExamId.ToString())
                    .SendAsync("StudentJoinedQueue", attempt.FullName, normalizedCode);
            }

            return Ok(new { Status = initialStatus, AttemptId = attempt.AttemptId });
        }

        // ==========================================
        // 3. API BẮT ĐẦU LÀM BÀI
        // ==========================================
        [HttpPost("Start")]
        public async Task<ActionResult<Examattempt>> StartExam([FromBody] ExamActionDto request)
        {
            string normalizedCode = request.Mssv?.Trim().ToUpper();
            var attempt = await _context.Examattempts
                .FirstOrDefaultAsync(a => a.ExamId == request.ExamId && a.Mssv == normalizedCode);

            if (attempt == null) return BadRequest(new { Message = "Chưa đăng ký." });
            if (attempt.Status == "WAITING") return Ok(new { Status = "WAITING" });

            return Ok(attempt);
        }

        // ==========================================
        // 4. API BÁO CÁO VI PHẠM (Đã đưa vào trong class)
        // ==========================================
        [HttpPost("ReportViolation")]
        public async Task<IActionResult> ReportViolation([FromBody] ExamActionDto request)
        {
            string normalizedCode = request.Mssv?.Trim().ToUpper();

            var attempt = await _context.Examattempts
                .FirstOrDefaultAsync(a => a.ExamId == request.ExamId && a.Mssv == normalizedCode);

            if (attempt == null) return NotFound(new { Message = "Không tìm thấy bài thi." });

            attempt.ViolationCount = (attempt.ViolationCount ?? 0) + 1;
            await _context.SaveChangesAsync();

            await _hubContext.Clients.Group(request.ExamId.ToString())
                .SendAsync("ReceiveViolation", request.FullName, normalizedCode);

            return Ok(new { Message = "Violation Recorded", Count = attempt.ViolationCount });
        }

        // ==========================================
        // 5. API Lấy danh sách
        // ==========================================
        [HttpGet("ByExam/{examId}")]
        public async Task<ActionResult<IEnumerable<Examattempt>>> GetAttemptsByExam(int examId)
        {
            return await _context.Examattempts
                .Where(a => a.ExamId == examId)
                .OrderByDescending(a => a.StartedAt)
                .ToListAsync();
        }

        // ==========================================
        // 6. Submit
        // ==========================================
        [HttpPost("Submit")]
        public async Task<IActionResult> SubmitExam([FromBody] SubmitExamRequest request)
        {
            string normalizedCode = request.StudentCode?.Trim().ToUpper();
            var attempt = await _context.Examattempts.FirstOrDefaultAsync(a => a.ExamId == request.ExamId && a.Mssv == normalizedCode);

            if (attempt != null)
            {
                attempt.Status = "SUBMITTED";
                attempt.TotalScore = (decimal)request.Score;
                attempt.SubmittedAt = DateTime.Now;

                if (request.Answers != null)
                {
                    var oldAnswers = _context.StudentAnswers.Where(s => s.AttemptId == attempt.AttemptId);
                    _context.StudentAnswers.RemoveRange(oldAnswers);
                    foreach (var ans in request.Answers)
                    {
                        _context.StudentAnswers.Add(new StudentAnswer
                        {
                            AttemptId = attempt.AttemptId,
                            QuestionId = ans.QuestionId,
                            SelectedOption = ans.SelectedOption
                        });
                    }
                }
                await _context.SaveChangesAsync();
                await _hubContext.Clients.Group(request.ExamId.ToString())
                    .SendAsync("ReceiveSubmission", request.StudentName, normalizedCode, request.Score);
            }
            return Ok();
        }

        // ==========================================
        // 7. Review
        // ==========================================
        [HttpGet("Review/{attemptId}")]
        public async Task<IActionResult> GetReview(int attemptId)
        {
            var details = await _context.StudentAnswers.Include(sa => sa.Question).Where(sa => sa.AttemptId == attemptId)
               .Select(sa => new { QuestionText = sa.Question.Content, CorrectOption = sa.Question.CorrectOption, SelectedOption = sa.SelectedOption })
               .ToListAsync();
            return Ok(details);
        }
    } // <-- ĐÂY LÀ DẤU ĐÓNG CỦA CLASS CONTROLLER (Mọi hàm phải nằm trên dòng này)

    // DTO Class (Nằm trong Namespace nhưng ngoài Class Controller -> OK)
    public class ExamActionDto
    {
        public int ExamId { get; set; }
        public string Mssv { get; set; }
        public string? FullName { get; set; }
    }
}