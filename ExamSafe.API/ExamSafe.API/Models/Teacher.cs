using System;
using System.Collections.Generic;

namespace ExamSafe.API.Models;

public partial class Teacher
{
    public int TeacherId { get; set; }

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? FullName { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
}
