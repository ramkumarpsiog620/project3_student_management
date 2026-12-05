using Xunit;
using Moq;
using project3.Interfaces;
using project3.Models;
using project3.Services;

namespace project3.tests;

public class DepartmentServiceTests
{
    [Fact]
    public void All_ReturnsDepartments()
    {
        var repo = new Mock<IDepartmentRepository>();
        var expected = new List<Department> { new() { DepartmentId = 1, DepartmentName = "ECE" }, new() { DepartmentId = 2, DepartmentName = "CSE" } };
        repo.Setup(r => r.All()).Returns(expected);
        var service = new DepartmentService(repo.Object);
        Assert.Equal(expected, service.All());
        repo.Verify(r => r.All(), Times.Once);
    }

    [Fact]
    public void All_RepositoryException_PropagatesException()
    {
        var repo = new Mock<IDepartmentRepository>();
        repo.Setup(r => r.All()).Throws(new InvalidOperationException("Simulated repository failure"));
        var service = new DepartmentService(repo.Object);
        var error = Assert.Throws<InvalidOperationException>(() => service.All());
        Assert.Equal("Simulated repository failure", error.Message);
    }
}
