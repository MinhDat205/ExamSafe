using System;
using System.Collections.Generic;

namespace ExamSafe.API.Models;

public partial class Studentanswer
{
    public int AnswerId { get; set; }

    public int AttemptId { get; set; }

    public int QuestionId { get; set; }

    public string SelectedOption { get; set; } = null!;

    public virtual Examattempt Attempt { get; set; } = null!;

    public virtual Question Question { get; set; } = null!;
}
