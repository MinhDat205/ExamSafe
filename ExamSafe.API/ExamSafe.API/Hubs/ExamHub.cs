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

        // --- SỬA LOGIC QUAN TRỌNG TẠI ĐÂY ---
        public async Task ReportViolation(string examId, string studentName, string studentCode)
        {
            if (int.TryParse(examId, out int eId))
            {
                // 1. Tìm hồ sơ trong DB
                var attempt = await _context.Examattempts
                    .FirstOrDefaultAsync(a => a.ExamId == eId && a.Mssv == studentCode);

                if (attempt == null)
                {
                    // [QUAN TRỌNG] Nếu chưa có hồ sơ (do lỗi StartExam), TỰ TẠO MỚI LUÔN
                    // Đây là cơ chế "Safety Net" giúp không bao giờ mất dữ liệu
                    attempt = new Examattempt
                    {
                        ExamId = eId,
                        Mssv = studentCode,
                        FullName = studentName,
                        StartedAt = DateTime.Now,
                        ViolationCount = 1, // Vi phạm lần đầu
                        TotalScore = 0
                    };
                    _context.Examattempts.Add(attempt);
                }
                else
                {
                    // Nếu đã có thì cộng thêm
                    attempt.ViolationCount = (attempt.ViolationCount ?? 0) + 1;
                }

                // 2. Lưu vào Database
                await _context.SaveChangesAsync();
            }

            // 3. Gửi thông báo Real-time (Không đổi)
            await Clients.Group(examId).SendAsync("ReceiveViolation", studentName, studentCode);
        }

        public async Task NotifySubmission(string examId, string studentName, string studentCode, double score)
        {
            await Clients.Group(examId).SendAsync("ReceiveSubmission", studentName, studentCode, score);
        }
    }
}