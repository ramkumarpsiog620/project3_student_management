using Microsoft.EntityFrameworkCore;
using project3.Data;
using project3.Interfaces;
using project3.Models;
namespace project3.Repositories;
public class UserRepository(ApplicationDbContext db) : IUserRepository
{
    public User? FindByEmail(string email) => db.Users.AsNoTracking().SingleOrDefault(u => u.Email == email);
    public User? FindById(int id) => db.Users.AsNoTracking().SingleOrDefault(u => u.UserId == id);
    public int Create(User user)
    {
        user.UserId = 0;
        var entry = db.Users.Add(user);
        db.SaveChanges();
        return entry.Entity.UserId;
    }
    public List<Student> Students(int department) => db.Users.AsNoTracking().Where(u => u.Designation == "Student" && u.DepartmentId == department).OrderBy(u => u.Name).Select(u => new Student(u.UserId,u.Name,u.DepartmentId)).ToList();
}
