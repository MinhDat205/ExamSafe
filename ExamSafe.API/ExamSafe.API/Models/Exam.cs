using System;
using System.Collections.Generic;

namespace ExamSafe.API.Models;

public partial class Exam
{
    public int ExamId { get; set; }

    public int TeacherId { get; set; }

    public string Title { get; set; } = null!;

    public string ExamCode { get; set; } = null!;

    public string? ExamPassword { get; set; }

    public int DurationMinutes { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public bool? IsScoreVisible { get; set; }

    public bool? IsTabTrackingEnabled { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Examattempt> Examattempts { get; set; } = new List<Examattempt>();

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    // public virtual Teacher Teacher { get; set; } = null!;
    public virtual Teacher? Teacher { get; set; }
}
