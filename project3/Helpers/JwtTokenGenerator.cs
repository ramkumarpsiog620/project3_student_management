using System.IdentityModel.Tokens.Jwt; using System.Security.Claims; using System.Text; using Microsoft.IdentityModel.Tokens; using project3.Models;
namespace project3.Helpers;
public class JwtTokenGenerator(IConfiguration config) {
 public string Generate(User u) {
 var claims=new[]{new Claim(ClaimTypes.NameIdentifier,u.UserId.ToString()),new Claim(ClaimTypes.Role,u.Designation),new Claim("departmentId",u.DepartmentId.ToString())};
 var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
 return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(config["Jwt:Issuer"],config["Jwt:Audience"],claims,expires:DateTime.UtcNow.AddHours(1),signingCredentials:new SigningCredentials(key,SecurityAlgorithms.HmacSha256)));
 }
}
