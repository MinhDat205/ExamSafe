using Microsoft.AspNetCore.SignalR;

namespace ExamSafe.API.Hubs
{
    public class ExamHub : Hub
    {
        // 1. Giáo viên/Sinh viên tham gia vào "Kênh" của đề thi này
        public async Task JoinExamGroup(string examId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, examId);
        }

        // 2. Sinh viên báo danh: "Em đã vào phòng thi"
        public async Task StudentLogin(string examId, string studentName, string studentCode)
        {
            // Báo cho Giáo viên (và mọi người trong phòng) biết có người mới
            await Clients.Group(examId).SendAsync("StudentJoined", studentName, studentCode);
        }

        // 3. Sinh viên báo cáo: "Em vừa rời tab!"
        public async Task ReportViolation(string examId, string studentName, string studentCode)
        {
            // Gửi cảnh báo đến Giáo viên
            await Clients.Group(examId).SendAsync("ReceiveViolation", studentName, studentCode);
        }

        // 4. Sinh viên nộp bài
        public async Task NotifySubmission(string examId, string studentName, string studentCode, double score)
        {
            await Clients.Group(examId).SendAsync("ReceiveSubmission", studentName, studentCode, score);
        }
    }
}