using System.ComponentModel.DataAnnotations;
namespace project3.DTOs;
public class RegisterRequest {
 [Required,StringLength(100)] public string Name {get;set;}="";
 public DateTime DateOfBirth {get;set;}
 [Required,EmailAddress,StringLength(255)] public string Email {get;set;}="";
 [Required,StringLength(128,MinimumLength=8)] public string Password {get;set;}="";
 [Required,RegularExpression("Student|Teacher")] public string Designation {get;set;}="Student";
 [Range(1,int.MaxValue)] public int DepartmentId {get;set;}
 public string? TeacherKey {get;set;}
}
public class LoginRequest { [Required,EmailAddress,StringLength(255)] public string Email {get;set;}=""; [Required,StringLength(128)] public string Password {get;set;}=""; }
public record AuthResponse(string Token,int UserId,string Name,string Designation,int DepartmentId);
public class AcademicRecordRequest { [Range(1,int.MaxValue)] public int StudentId {get;set;} [Range(1,int.MaxValue)] public int SubjectId {get;set;} [Range(typeof(decimal),"0","100")] public decimal Marks {get;set;} }
public class UpdateMarksRequest { [Range(typeof(decimal),"0","100")] public decimal Marks {get;set;} }
