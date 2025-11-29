using System;
using System.Collections.Generic;

namespace LearningSystem.Models;

public partial class Exam
{
    public int ExamId { get; set; }

    public int Chapter { get; set; }

    public DateTime? ExamDate { get; set; }

    public string? ExamTitle { get; set; }

    public virtual ICollection<ExamResult> ExamResults { get; set; } = new List<ExamResult>();

    public virtual ICollection<StudentExamAnswer> StudentExamAnswers { get; set; } = new List<StudentExamAnswer>();

    public virtual ICollection<QuestionBank> Questions { get; set; } = new List<QuestionBank>();
}
