using System;
using System.Collections.Generic;

namespace LearningSystem.Models;

public partial class QuestionBank
{
    public int QuestionId { get; set; }

    public string QuestionText { get; set; } = null!;

    public string? OptionA { get; set; }

    public string? OptionB { get; set; }

    public string? OptionC { get; set; }

    public string? OptionD { get; set; }

    public string? CorrectAnswer { get; set; }

    public string? DifficultyLevel { get; set; }

    public string? Chapter { get; set; }

    public int LectureId { get; set; }

    public string? AddedBy { get; set; }
    public AppUser Admin { get; set; }

    //public virtual AspNetUser? AddedByNavigation { get; set; }

    public virtual Lecture Lecture { get; set; } = null!;

    public virtual ICollection<StudentExamAnswer> StudentExamAnswers { get; set; } = new List<StudentExamAnswer>();

    public virtual ICollection<StudentQuizAnswer> StudentQuizAnswers { get; set; } = new List<StudentQuizAnswer>();

    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();

    public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
}
