namespace project3.DTOs;

public record DepartmentResponse(int DepartmentId, string DepartmentName);
public record SubjectResponse(int SubjectId, string SubjectName, int DepartmentId);
