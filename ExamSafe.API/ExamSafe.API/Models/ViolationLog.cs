using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamSafe.API.Models;

public class ViolationLog
{
    [Key]
    public int ViolationId { get; set; }

    public int AttemptId { get; set; } // Liên kết với lượt thi

    [Required]
    public string ViolationType { get; set; } = null!; // Loại vi phạm (e.g., "No Person", "Multiple People")

    public DateTime Timestamp { get; set; } = DateTime.Now;

    public string? EvidenceImageBase64 { get; set; } // Ảnh chụp bằng chứng (dạng chuỗi Base64)

    public string? Note { get; set; }

    [ForeignKey("AttemptId")]
    public virtual Examattempt? ExamAttempt { get; set; }
}
