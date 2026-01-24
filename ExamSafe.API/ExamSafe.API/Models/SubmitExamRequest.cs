using System.Collections.Generic;

namespace ExamSafe.API.Models
{
    // Class con để chứa từng câu trả lời (DTO)
    public class StudentAnswerDto
    {
        public int QuestionId { get; set; }
        public string SelectedOption { get; set; } // "A", "B", "C" hoặc "D"
    }

    public class SubmitExamRequest
    {
        public int ExamId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentCode { get; set; } = string.Empty;
        public float Score { get; set; }
        public DateTime SubmittedAt { get; set; }

        // --- MỚI: Thêm danh sách câu trả lời ---
        public List<StudentAnswerDto> Answers { get; set; } = new List<StudentAnswerDto>();
    }
}