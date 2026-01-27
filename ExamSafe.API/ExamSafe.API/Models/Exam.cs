using System;
using System.Collections.Generic;

namespace ExamSafe.API.Models;

public partial class Exam
{
    public int ExamId { get; set; }

    public int TeacherId { get; set; }

    public string Title { get; set; } = null!;

    // --- ĐÃ SỬA: Thêm dấu ? để cho phép null (Vì Controller sẽ tự sinh mã này) ---
    public string? ExamCode { get; set; }

    public string? ExamPassword { get; set; }

    public int DurationMinutes { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public bool? IsScoreVisible { get; set; }

    public bool? IsTabTrackingEnabled { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Examattempt> Examattempts { get; set; } = new List<Examattempt>();

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual Teacher? Teacher { get; set; }

    public bool IsQueueEnabled { get; set; }
}