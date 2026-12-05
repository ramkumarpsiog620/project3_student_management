namespace project3.Models;

public record AcademicRecordDetails(int RecordId, int StudentId, string StudentName, int SubjectId, string SubjectName, decimal Marks, int CreatedBy, DateTime CreatedAt, DateTime? UpdatedAt);
