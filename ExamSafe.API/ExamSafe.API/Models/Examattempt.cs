using System;
using System.Collections.Generic;

namespace ExamSafe.API.Models;

public partial class Examattempt
{
    public int AttemptId { get; set; }

    public int ExamId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Mssv { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public string? Status { get; set; }

    public decimal? TotalScore { get; set; }

    public int? ViolationCount { get; set; }

    public virtual Exam Exam { get; set; } = null!;

    public virtual ICollection<Studentanswer> Studentanswers { get; set; } = new List<Studentanswer>();
}
