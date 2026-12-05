using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Authorization; using project3.Interfaces; using project3.DTOs;
namespace project3.Controllers;
[ApiController,Route("api/auth"),AllowAnonymous]
public class AuthController(IAuthService service):ControllerBase {
 [HttpPost("register")] public IActionResult Register(RegisterRequest r)=>StatusCode(201,new {userId=service.Register(r)});
 [HttpPost("login")] public IActionResult Login(LoginRequest r)=>Ok(service.Login(r));
}
