using System;
using System.Collections.Generic;

namespace LearningSystem.Models;

public partial class Quiz
{
    public int QuizId { get; set; }

    public int LectureId { get; set; }

    public virtual Lecture Lecture { get; set; } = null!;

    public virtual ICollection<QuizResult> QuizResults { get; set; } = new List<QuizResult>();

    public virtual ICollection<StudentQuizAnswer> StudentQuizAnswers { get; set; } = new List<StudentQuizAnswer>();

    public virtual ICollection<QuestionBank> Questions { get; set; } = new List<QuestionBank>();
}
