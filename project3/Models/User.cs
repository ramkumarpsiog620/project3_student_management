using System;
using System.Collections.Generic;

namespace project3.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Designation { get; set; } = null!;

    public int DepartmentId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<AcademicRecord> AcademicRecordCreatedByNavigations { get; set; } = new List<AcademicRecord>();

    public virtual ICollection<AcademicRecord> AcademicRecordStudents { get; set; } = new List<AcademicRecord>();

    public virtual Department Department { get; set; } = null!;
}
