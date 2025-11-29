using System;
using System.Collections.Generic;

namespace LearningSystem.Models;

public partial class Parent
{
    public int ParentId { get; set; }

    public string ParentFirstName { get; set; } = null!;

    public string ParentLastName { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string? Profession { get; set; }

    public string? StudentId { get; set; }
    public  AppUser Student { get; set; }

    //public virtual AspNetUser? Student { get; set; }
}
