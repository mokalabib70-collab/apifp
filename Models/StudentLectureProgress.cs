using System;
using System.Collections.Generic;

namespace LearningSystem.Models;

public partial class StudentLectureProgress
{
    public int ProgressId { get; set; }

    public string? StudentId { get; set; }
    public AppUser Student { get; set; }

    public int LectureId { get; set; }

    public int CurrentStep { get; set; }

    public DateTime? LastUpdated { get; set; }

    public virtual Lecture Lecture { get; set; } = null!;

    //public virtual AspNetUser? Student { get; set; }
}
