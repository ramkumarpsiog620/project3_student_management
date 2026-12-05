using project3.Interfaces; using project3.Models;
namespace project3.Services;
public class DepartmentService(IDepartmentRepository repo):IDepartmentService { public List<Department> All()=>repo.All(); }
