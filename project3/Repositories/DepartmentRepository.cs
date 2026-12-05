using Microsoft.EntityFrameworkCore;
using project3.Data;
using project3.Interfaces;
using project3.Models;
namespace project3.Repositories;
public class DepartmentRepository(ApplicationDbContext db) : IDepartmentRepository
{
    public List<Department> All() => db.Departments.AsNoTracking().OrderBy(d => d.DepartmentId).ToList();
    public bool Exists(int id) => db.Departments.Any(d => d.DepartmentId == id);
}
