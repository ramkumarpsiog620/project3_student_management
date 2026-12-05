using Microsoft.EntityFrameworkCore;
using project3.Data;
using project3.Interfaces;
using project3.Models;
namespace project3.Repositories;
public class AcademicRecordRepository(ApplicationDbContext db) : IAcademicRecordRepository
{
    private IQueryable<AcademicRecord> Scoped(int department) => db.AcademicRecords.Where(a => db.Users.Any(u => u.UserId == a.StudentId && u.DepartmentId == department) && db.Subjects.Any(s => s.SubjectId == a.SubjectId && s.DepartmentId == department));
    private List<AcademicRecordDetails> Read(IQueryable<AcademicRecord> rows) =>
        (from a in rows.AsNoTracking()
         join u in db.Users on a.StudentId equals u.UserId
         join s in db.Subjects on a.SubjectId equals s.SubjectId
         orderby a.RecordId
         select new AcademicRecordDetails(a.RecordId,a.StudentId,u.Name,a.SubjectId,s.SubjectName,a.Marks,a.CreatedBy,a.CreatedAt,a.UpdatedAt)).ToList();
    public List<AcademicRecordDetails> ByDepartment(int department) => Read(Scoped(department));
    public List<AcademicRecordDetails> ByStudent(int student) => Read(db.AcademicRecords.Where(a => a.StudentId == student));
    public int Add(int student,int subject,decimal marks,int teacher,int department)
    {
        using var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
        if (!db.Users.Any(u => u.UserId == student && u.Designation == "Student" && u.DepartmentId == department) || !db.Subjects.Any(s => s.SubjectId == subject && s.DepartmentId == department)) return 0;
        var row = new AcademicRecord { StudentId = student, SubjectId = subject, Marks = marks, CreatedBy = teacher };
        db.AcademicRecords.Add(row);
        db.SaveChanges();
        transaction.Commit();
        return row.RecordId;
    }
    public bool Update(int id,decimal marks,int department) => Scoped(department).Where(a => a.RecordId == id).ExecuteUpdate(s => s.SetProperty(a => a.Marks, marks).SetProperty(a => a.UpdatedAt, a => (DateTime?)DateTime.UtcNow)) > 0;
    public bool Delete(int id,int department) => Scoped(department).Where(a => a.RecordId == id).ExecuteDelete() > 0;
}
