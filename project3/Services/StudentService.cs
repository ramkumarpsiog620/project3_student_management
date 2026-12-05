using project3.Interfaces; using project3.Models;
namespace project3.Services;
public class StudentService(IUserRepository repo):IStudentService { public List<Student> All(int department)=>repo.Students(department); }
