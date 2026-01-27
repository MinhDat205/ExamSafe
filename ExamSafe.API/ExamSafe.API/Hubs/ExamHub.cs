using ExamSafe.API.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore; // Cần thêm dòng này để dùng EF Core

namespace ExamSafe.API.Hubs
{
    public class ExamHub : Hub
    {
        private readonly ExamSafeDbContext _context; // Inject DB Context

        public ExamHub(ExamSafeDbContext context)
        {
            _context = context;
        }

        // 1. Giáo viên tham gia kênh Monitor
        public async Task JoinExamGroup(string examId)
        {
            if (string.IsNullOrEmpty(examId)) return;
            await Groups.AddToGroupAsync(Context.ConnectionId, examId);
        }

        // 2. Sinh viên tham gia sảnh chờ
        public async Task StudentEnterLobby(string examId, string studentName, string studentCode)
        {
            if (string.IsNullOrEmpty(examId)) return;
            string normalizedCode = studentCode.Trim().ToUpper();
            string personalGroup = $"User_{examId}_{normalizedCode}";
            await Groups.AddToGroupAsync(Context.ConnectionId, personalGroup);
            await Clients.Group(examId).SendAsync("StudentJoinedQueue", studentName, normalizedCode);
        }

        // 3. [QUAN TRỌNG] Báo cáo vi phạm (Đã sửa để LƯU VÀO DATABASE)
        public async Task ReportViolation(string examId, string studentName, string studentCode)
        {
            if (int.TryParse(examId, out int eId))
            {
                string normalizedCode = studentCode.Trim().ToUpper();

                // Tìm sinh viên trong DB
                var attempt = await _context.Examattempts
                    .FirstOrDefaultAsync(a => a.ExamId == eId && a.Mssv == normalizedCode);

                if (attempt != null)
                {
                    // Cộng dồn số lỗi
                    attempt.ViolationCount = (attempt.ViolationCount ?? 0) + 1;
                    await _context.SaveChangesAsync(); // Lưu ngay lập tức
                }
            }

            // Gửi thông báo cho Giáo viên (Real-time)
            await Clients.Group(examId).SendAsync("ReceiveViolation", studentName, studentCode);
        }

        // 4. Báo nộp bài
        public async Task NotifySubmission(string examId, string studentName, string studentCode, double score)
        {
            await Clients.Group(examId).SendAsync("ReceiveSubmission", studentName, studentCode, score);
        }

        // 5. Sinh viên vào làm bài
        public async Task StudentLogin(string examId, string studentName, string studentCode)
        {
            await Clients.Group(examId).SendAsync("StudentJoined", studentName, studentCode);
        }
    }
}