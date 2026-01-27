using ExamSafe.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamSafe.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly ExamSafeDbContext _context;

        public LocationController(ExamSafeDbContext context)
        {
            _context = context;
        }

        // 1. CẬP NHẬT VỊ TRÍ HIỆN TẠI CỦA THÍ SINH
        [HttpPost("Track")]
        public async Task<IActionResult> TrackLocation([FromBody] StudentLocation location)
        {
            if (location.AttemptId <= 0) return BadRequest("Thiếu thông tin lượt thi.");

            // Tự động lấy IP Address từ Request Header
            location.IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            
            // Nếu chạy qua Proxy/Load Balancer, lấy IP thực từ Header X-Forwarded-For
            if (Request.Headers.ContainsKey("X-Forwarded-For"))
            {
                location.IpAddress = Request.Headers["X-Forwarded-For"];
            }

            // Lấy thông tin trình duyệt
            location.DeviceInfo = Request.Headers["User-Agent"].ToString();
            
            location.Timestamp = DateTime.Now;

            _context.StudentLocations.Add(location);
            await _context.SaveChangesAsync();

            return Ok(new { 
                status = "Success", 
                ip = location.IpAddress, 
                time = location.Timestamp 
            });
        }

        // 2. LẤY DANH SÁCH CÁC ĐIỂM ĐỊNH VỊ CỦA THÍ SINH (Cho giáo viên kiểm tra)
        [HttpGet("History/{attemptId}")]
        public async Task<ActionResult<IEnumerable<StudentLocation>>> GetLocationHistory(int attemptId)
        {
            var locations = await _context.StudentLocations
                .Where(l => l.AttemptId == attemptId)
                .OrderBy(l => l.Timestamp)
                .ToListAsync();

            return locations;
        }
    }
}
