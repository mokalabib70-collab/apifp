using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LearningSystem.Models;

public partial class AccessCode
{
    public int CodeId { get; set; }

    public string CodeValue { get; set; } = null!;

    public int? LectureId { get; set; }

    public string? StudentId { get; set; }
    public AppUser Student { get; set; }

    public bool? IsUsed { get; set; }

    public DateTime? PurchaseDate { get; set; }

    public virtual Lecture? Lecture { get; set; }

    //public virtual AspNetUser? Student { get; set; }
}
