
using project3.Interfaces;
using project3.DTOs;
using project3.Models;
using project3.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace project3.Services;

public class AuthService(
    IUserRepository users,
    IDepartmentRepository departments,
    IPasswordHasher<User> hasher,
    JwtTokenGenerator jwt,
    IConfiguration config) : IAuthService
{
    public int Register(RegisterRequest r)
    {
        // 1. Validate registration details

        if (string.IsNullOrWhiteSpace(r.Name) ||
            r.DateOfBirth == default ||
            r.DateOfBirth.Date >= DateTime.UtcNow.Date ||
            !departments.Exists(r.DepartmentId) ||
            r.Password.Length < 8 ||
            r.Designation is not ("Student" or "Teacher"))
        {
            throw new ApiException(400,
                "Invalid registration details");
        }

        // 2. Validate teacher registration key

        if (r.Designation == "Teacher")
        {
            var key = config["Registration:TeacherKey"];

            if (string.IsNullOrEmpty(key) ||
                !CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(key),
                    Encoding.UTF8.GetBytes(r.TeacherKey ?? "")))
            {
                throw new ApiException(403,
                    "Teacher registration not authorized");
            }
        }

        // 3. Check whether email already exists

        var email = r.Email.Trim().ToLowerInvariant();

        if (users.FindByEmail(email) != null)
        {
            throw new ApiException(409,
                "Email already registered");
        }

        // 4. Create user object

        var u = new User
        {
            Name = r.Name.Trim(),
            DateOfBirth = DateOnly.FromDateTime(r.DateOfBirth),
            Email = email,
            Designation = r.Designation,
            DepartmentId = r.DepartmentId
        };

        // 5. Hash password
        u.PasswordHash = hasher.HashPassword(u, r.Password);

        // 6. Save user using EF Core repository

        try
        {
            return users.Create(u);
        }
        catch (DbUpdateException e)
            when (e.InnerException is SqlException sql
                  && sql.Number is 2601 or 2627)
        {
            throw new ApiException(409,
                "Email already registered");
        }
    }

    public AuthResponse Login(LoginRequest r)
    {
        // 1. Find user by email

        var u = users.FindByEmail(
            r.Email.Trim().ToLowerInvariant());

        // 2. Verify password

        if (u == null ||
            hasher.VerifyHashedPassword(
                u,
                u.PasswordHash,
                r.Password) == PasswordVerificationResult.Failed)
        {
            throw new ApiException(401,
                "Invalid email or password");
        }

        // 3. Generate JWT and return user details

        return new AuthResponse(
            jwt.Generate(u),
            u.UserId,
            u.Name,
            u.Designation,
            u.DepartmentId
        );
    }
}
