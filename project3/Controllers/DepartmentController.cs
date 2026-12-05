using project3.DTOs;
using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Authorization; using project3.Interfaces;
namespace project3.Controllers;
[ApiController,Route("api/departments"),AllowAnonymous]
public class DepartmentController(IDepartmentService service):ApiControllerBase { [HttpGet] public IActionResult Get()=>Ok(service.All().Select(d => new DepartmentResponse(d.DepartmentId, d.DepartmentName))); }
