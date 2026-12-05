using System;
using System.Collections.Generic;

namespace project3.Models;

public partial class AcademicRecord
{
    public int RecordId { get; set; }

    public int StudentId { get; set; }

    public int SubjectId { get; set; }

    public decimal Marks { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User Student { get; set; } = null!;

    public virtual Subject Subject { get; set; } = null!;
}
