using project3.DTOs;
using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Authorization; using project3.Interfaces;
namespace project3.Controllers;
[ApiController,Route("api/subjects"),Authorize]
public class SubjectController(ISubjectService service):ApiControllerBase { [HttpGet] public IActionResult Get()=>Ok(service.All(DepartmentId).Select(s => new SubjectResponse(s.SubjectId, s.SubjectName, s.DepartmentId))); }
