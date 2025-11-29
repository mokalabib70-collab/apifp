using System;
using System.Collections.Generic;

namespace LearningSystem.Models;

public partial class HomeworkSubmission
{
    public int SubmissionId { get; set; }

    public string? StudentId { get; set; }
    public AppUser Student { get; set; }

    public int LectureId { get; set; }

    public string FileUrl { get; set; } = null!;

    public DateTime? SubmissionDate { get; set; }

    public virtual Lecture Lecture { get; set; } = null!;

    //public virtual AspNetUser? Student { get; set; }
}
