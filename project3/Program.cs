
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using project3.Data;
using project3.Models;
using project3.Interfaces;
using project3.Repositories;
using project3.Services;
using project3.Helpers;

var builder = WebApplication.CreateBuilder(args);

// 1. JWT Configuration

var key = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "Set Jwt:Key using dotnet user-secrets");

if (Encoding.UTF8.GetByteCount(key) < 32)
{
    throw new InvalidOperationException(
        "JWT key must be at least 32 bytes");
}

// 2. Controllers and OpenAPI

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

// 3. EF Core Database Configuration

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

// 4. Swagger Configuration

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AcademicOne - EF Core Database First API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
});

// 5. JWT Authentication

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer =
                    builder.Configuration["Jwt:Issuer"],

                ValidateAudience = true,
                ValidAudience =
                    builder.Configuration["Jwt:Audience"],

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(key)),

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization();

// 6. Password Hashing and JWT Helper

builder.Services.AddScoped<
    IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddScoped<JwtTokenGenerator>();

// 7. Repository Dependency Injection

builder.Services.AddScoped<
    IUserRepository, UserRepository>();

builder.Services.AddScoped<
    IDepartmentRepository, DepartmentRepository>();

builder.Services.AddScoped<
    ISubjectRepository, SubjectRepository>();

builder.Services.AddScoped<
    IAcademicRecordRepository, AcademicRecordRepository>();

// 8. Service Dependency Injection

builder.Services.AddScoped<
    IAuthService, AuthService>();

builder.Services.AddScoped<
    IDepartmentService, DepartmentService>();

builder.Services.AddScoped<
    ISubjectService, SubjectService>();

builder.Services.AddScoped<
    IStudentService, StudentService>();

builder.Services.AddScoped<
    IAcademicRecordService, AcademicRecordService>();

// 9. CORS Configuration for React

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// 10. Global Exception Handling

app.UseExceptionHandler(error =>
{
    error.Run(async context =>
    {
        var exception = context.Features
            .Get<Microsoft.AspNetCore.Diagnostics
                .IExceptionHandlerFeature>()?.Error;

        var status = exception is ApiException api
            ? api.Status
            : 500;

        context.Response.StatusCode = status;

        await context.Response.WriteAsJsonAsync(new
        {
            message = exception is ApiException
                ? exception.Message
                : "Unexpected server error"
        });
    });
});

// 11. Swagger Middleware

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 12. HTTP Request Pipeline

app.UseHttpsRedirection();

// NEW: Serve React frontend from wwwroot

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("ReactPolicy");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

// NEW: Return 404 for unknown API endpoints

app.MapFallback("/api/{**path}", () =>
    Results.NotFound(new
    {
        message = "API endpoint not found"
    }));

// NEW: Support React client-side routing

app.MapFallbackToFile("index.html");

app.Run();
