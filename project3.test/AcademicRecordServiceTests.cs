using Xunit;
using Moq;
using project3.DTOs;
using project3.Helpers;
using project3.Interfaces;
using project3.Services;
using project3.Models;

namespace project3.tests;

public class AcademicRecordServiceTests
{
    private readonly Mock<IAcademicRecordRepository> records = new();
    private readonly Mock<IUserRepository> users = new();
    private readonly Mock<ISubjectRepository> subjects = new();
    private readonly AcademicRecordService service;

    public AcademicRecordServiceTests()
    {
        service = new AcademicRecordService(records.Object, users.Object, subjects.Object);
        users.Setup(r => r.FindById(7)).Returns(new User { UserId = 7, Name = "Student", DateOfBirth = new DateOnly(2003, 1, 1),
            Email = "student@example.com", PasswordHash = "hash", Designation = "Student", DepartmentId = 1 });
        subjects.Setup(r => r.Find(3)).Returns(new Subject { SubjectId = 3, SubjectName = "Embedded Systems", DepartmentId = 1 });
    }

    private static AcademicRecordRequest Request(decimal marks = 85) => new()
        { StudentId = 7, SubjectId = 3, Marks = marks };

    [Fact]
    public void Add_ValidRecord_ReturnsId()
    {
        records.Setup(r => r.Add(7, 3, 85m, 9, 1)).Returns(12);
        Assert.Equal(12, service.Add(Request(), 9, 1));
        records.Verify(r => r.Add(7, 3, 85m, 9, 1), Times.Once);
    }

    [Fact]
    public void Add_InvalidMarks_Throws400()
    {
        Assert.Equal(400, Assert.Throws<ApiException>(() => service.Add(Request(150), 9, 1)).Status);
        records.Verify(r => r.Add(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void Add_StudentNotFound_Throws400()
    {
        users.Setup(r => r.FindById(7)).Returns((User?)null);
        Assert.Equal(400, Assert.Throws<ApiException>(() => service.Add(Request(), 9, 1)).Status);
    }

    [Fact]
    public void Add_DepartmentMismatch_Throws400()
    {
        Assert.Equal(400, Assert.Throws<ApiException>(() => service.Add(Request(), 9, 2)).Status);
        records.Verify(r => r.Add(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void Update_ValidMarks_CallsRepository()
    {
        records.Setup(r => r.Update(12, 95m, 1)).Returns(true);
        service.Update(12, 95m, 1);
        records.Verify(r => r.Update(12, 95m, 1), Times.Once);
    }

    [Fact]
    public void Update_MissingRecord_Throws404()
    {
        records.Setup(r => r.Update(12, 95m, 1)).Returns(false);
        Assert.Equal(404, Assert.Throws<ApiException>(() => service.Update(12, 95m, 1)).Status);
    }

    [Fact]
    public void Delete_ExistingRecord_CallsRepository()
    {
        records.Setup(r => r.Delete(12, 1)).Returns(true);
        service.Delete(12, 1);
        records.Verify(r => r.Delete(12, 1), Times.Once);
    }

    [Fact]
    public void Delete_MissingRecord_Throws404()
    {
        records.Setup(r => r.Delete(12, 1)).Returns(false);
        Assert.Equal(404, Assert.Throws<ApiException>(() => service.Delete(12, 1)).Status);
    }

    [Fact]
    public void Mine_ReturnsStudentRecords()
    {
        var expected = new List<AcademicRecordDetails> { new(12, 7, "Student", 3, "Embedded Systems", 85m, 9, DateTime.UtcNow, null) };
        records.Setup(r => r.ByStudent(7)).Returns(expected);
        Assert.Equal(expected, service.Mine(7));
        records.Verify(r => r.ByStudent(7), Times.Once);
    }
}
