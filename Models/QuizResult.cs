using System;
using System.Collections.Generic;

namespace LearningSystem.Models;

public partial class QuizResult
{
    public int ResultId { get; set; }

    public int QuizId { get; set; }

    public string? StudentId { get; set; }
    public AppUser Student { get; set; }

    public int? Score { get; set; }

    public bool? Passed { get; set; }

    public virtual Quiz Quiz { get; set; } = null!;

    //public virtual AspNetUser? Student { get; set; }
}
