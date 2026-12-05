using project3.Interfaces; using project3.Models;
namespace project3.Services;
public class SubjectService(ISubjectRepository repo):ISubjectService { public List<Subject> All(int department)=>repo.ByDepartment(department); }
