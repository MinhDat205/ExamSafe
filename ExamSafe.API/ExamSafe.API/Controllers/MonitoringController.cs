using ExamSafe.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamSafe.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MonitoringController : ControllerBase
    {
        private readonly ExamSafeDbContext _context;

        public MonitoringController(ExamSafeDbContext context)
        {
            _context = context;
        }

        // 1. GỬI CẢNH BÁO VI PHẠM TỪ CLIENT
        [HttpPost("LogViolation")]
        public async Task<IActionResult> LogViolation([FromBody] ViolationLog log)
        {
            if (log == null) return BadRequest();

            log.Timestamp = DateTime.Now;
            _context.ViolationLogs.Add(log);

            // Tự động tăng số lần vi phạm trong bảng ExamAttempt
            var attempt = await _context.Examattempts.FindAsync(log.AttemptId);
            if (attempt != null)
            {
                attempt.ViolationCount = (attempt.ViolationCount ?? 0) + 1;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã ghi nhận vi phạm", count = attempt?.ViolationCount });
        }

        // 2. LẤY DANH SÁCH VI PHẠM CỦA MỘT LƯỢT THI (Dành cho giáo viên)
        [HttpGet("Attempt/{attemptId}")]
        public async Task<ActionResult<IEnumerable<ViolationLog>>> GetViolationsByAttempt(int attemptId)
        {
            return await _context.ViolationLogs
                .Where(v => v.AttemptId == attemptId)
                .OrderByDescending(v => v.Timestamp)
                .ToListAsync();
        }
    }
}
