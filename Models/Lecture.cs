using System;
using System.Collections.Generic;

namespace LearningSystem.Models;

public partial class Lecture
{
    public int LectureId { get; set; }

    public int DisplayOrder { get; set; }

    public int? Chapter { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string VideoUrl { get; set; } = null!;

    public string? HomeworkUrl { get; set; }

    public DateTime? UploadDate { get; set; }

    public string? UploadedBy { get; set; }
    public string? ImageUrl { get; set; }
    public AppUser Admin { get; set; }

    public virtual ICollection<AccessCode> AccessCodes { get; set; } = new List<AccessCode>();

    public virtual ICollection<HomeworkSubmission> HomeworkSubmissions { get; set; } = new List<HomeworkSubmission>();

    public virtual ICollection<QuestionBank> QuestionBanks { get; set; } = new List<QuestionBank>();

    public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();

    public virtual ICollection<StudentLectureProgress> StudentLectureProgresses { get; set; } = new List<StudentLectureProgress>();

    //public virtual AspNetUser? UploadedByNavigation { get; set; }
}
