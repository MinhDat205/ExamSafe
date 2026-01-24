using ExamSafe.API.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace ExamSafe.API.Hubs
{
    public class ExamHub : Hub
    {
        private readonly ExamSafeDbContext _context;

        public ExamHub(ExamSafeDbContext context)
        {
            _context = context;
        }

        public async Task JoinExamGroup(string examId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, examId);
        }

        public async Task StudentLogin(string examId, string studentName, string studentCode)
        {
            await Clients.Group(examId).SendAsync("StudentJoined", studentName, studentCode);
        }

        // --- SỬA LOGIC LƯU LỖI (Khớp với Model Examattempt) ---
        public async Task ReportViolation(string examId, string studentName, string studentCode)
        {
            if (int.TryParse(examId, out int eId))
            {
                // Tìm bài làm dựa trên ExamId và MSSV (Cột Mssv trong Model)
                var attempt = await _context.Examattempts
                    .FirstOrDefaultAsync(a => a.ExamId == eId && a.Mssv == studentCode); //

                if (attempt != null)
                {
                    // Tăng số lỗi và Lưu vào DB
                    attempt.ViolationCount = (attempt.ViolationCount ?? 0) + 1;
                    await _context.SaveChangesAsync();
                }
            }

            // Gửi thông báo Real-time cho Giáo viên
            await Clients.Group(examId).SendAsync("ReceiveViolation", studentName, studentCode);
        }

        public async Task NotifySubmission(string examId, string studentName, string studentCode, double score)
        {
            await Clients.Group(examId).SendAsync("ReceiveSubmission", studentName, studentCode, score);
        }
    }
}