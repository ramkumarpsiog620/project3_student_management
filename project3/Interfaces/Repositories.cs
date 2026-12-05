using project3.Models;
namespace project3.Interfaces;
public interface IUserRepository { User? FindByEmail(string email); User? FindById(int id); int Create(User user); List<Student> Students(int department); }
public interface IDepartmentRepository { List<Department> All(); bool Exists(int id); }
public interface ISubjectRepository { List<Subject> ByDepartment(int department); Subject? Find(int id); }
public interface IAcademicRecordRepository { List<AcademicRecordDetails> ByDepartment(int department); List<AcademicRecordDetails> ByStudent(int student); int Add(int student,int subject,decimal marks,int teacher,int department); bool Update(int id,decimal marks,int department); bool Delete(int id,int department); }
