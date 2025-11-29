using System;
using System.Collections.Generic;

namespace LearningSystem.Models;

public partial class StudentQuizAnswer
{
    public int AnswerId { get; set; }

    public int QuizId { get; set; }

    public int QuestionId { get; set; }

    public string? StudentId { get; set; }
    public AppUser Student { get; set; }

    public string StudentAnswer { get; set; } = null!;

    public bool StudentAnswerIsCorrect { get; set; }

    public DateTime? AnswerDate { get; set; }

    public virtual QuestionBank Question { get; set; } = null!;

    public virtual Quiz Quiz { get; set; } = null!;

    //public virtual AspNetUser? Student { get; set; }
}
