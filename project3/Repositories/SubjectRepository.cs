using Microsoft.EntityFrameworkCore;
using project3.Data;
using project3.Interfaces;
using project3.Models;
namespace project3.Repositories;
public class SubjectRepository(ApplicationDbContext db) : ISubjectRepository
{
    public List<Subject> ByDepartment(int department) => db.Subjects.AsNoTracking().Where(s => s.DepartmentId == department).OrderBy(s => s.SubjectId).ToList();
    public Subject? Find(int id) => db.Subjects.AsNoTracking().SingleOrDefault(s => s.SubjectId == id);
}
