using System;
using System.Collections.Generic;

namespace ExamSafe.API.Models;

public partial class Question
{
    public int QuestionId { get; set; }

    public int ExamId { get; set; }

    public string Content { get; set; } = null!;

    public string OptionA { get; set; } = null!;

    public string OptionB { get; set; } = null!;

    public string OptionC { get; set; } = null!;

    public string OptionD { get; set; } = null!;

    public string CorrectOption { get; set; } = null!;

    public virtual Exam? Exam { get; set; }

    public virtual ICollection<Studentanswer> Studentanswers { get; set; } = new List<Studentanswer>();
}
