using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Authorization; using project3.Interfaces;
namespace project3.Controllers;
[ApiController,Route("api/students"),Authorize(Roles="Teacher")]
public class StudentController(IStudentService service):ApiControllerBase { [HttpGet] public IActionResult Get()=>Ok(service.All(DepartmentId)); }
