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

        // Hàm này giúp Controller kết nối được với Database
        public ExamsController(ExamSafeDbContext context)
        {
            _context = context;
        }

        // API 1: Lấy danh sách tất cả bài thi
        // GET: api/Exams
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Exam>>> GetExams()
        {
            // Lấy dữ liệu từ bảng Exams và trả về
            return await _context.Exams.ToListAsync();
        }

        // API 2: Tạo bài thi mới (Test thử)
        // POST: api/Exams
        [HttpPost]
        public async Task<ActionResult<Exam>> PostExam(Exam exam)
        {
            _context.Exams.Add(exam);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetExams", new { id = exam.ExamId }, exam);
        }
    }
}
