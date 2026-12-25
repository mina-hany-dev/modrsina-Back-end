using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Modrsina.Application.Implementation;
using Modrsina.Application.Implementation.DashboardImplementation;
using Modrsina.Application.Interface;
using Modrsina.Application.Interface.DashboardInterfaces;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.DependencyInjection;
using Modrsina.Infrastructure.Repositories;
using Modrsina.Infrastructure.ServiceImplementation;
using Modrsina.Infrastructure.Services;
using Modrsina.Middlewares;

namespace Modrsina
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Infrastructure
            builder.Services.AddInfrastructure(builder.Configuration);

            // HTTP Context
            builder.Services.AddHttpContextAccessor();

            // JWT Settings
            var jwtSettings = builder.Configuration
                .GetSection("JwtSettings");

            var secretKey = jwtSettings["SecretKey"]
                ?? throw new InvalidOperationException(
                    "JWT SecretKey is missing.");

            var issuer = jwtSettings["Issuer"]
                ?? throw new InvalidOperationException(
                    "JWT Issuer is missing.");

            var audience = jwtSettings["Audience"]
                ?? throw new InvalidOperationException(
                    "JWT Audience is missing.");

            // Authentication
            builder.Services
                .AddAuthentication(
                    JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters =
                        new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidIssuer = issuer,

                            ValidateAudience = true,
                            ValidAudience = audience,

                            ValidateIssuerSigningKey = true,
                            IssuerSigningKey =
                                new SymmetricSecurityKey(
                                    Encoding.UTF8.GetBytes(secretKey)),

                            ValidateLifetime = true,
                            ClockSkew = TimeSpan.FromSeconds(30),

                            NameClaimType =
                                ClaimTypes.NameIdentifier,

                            RoleClaimType = ClaimTypes.Role
                        };
                });

            builder.Services.AddAuthorization();

            // Dependency Injection
            builder.Services.AddScoped<IUserRepo, UserRepo>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ICourse, CourseRepo>();
            builder.Services.AddScoped<IPlan, PlanRepo>();
            builder.Services.AddScoped<ITeacherPlan, TeacherPlanRepo>();
            builder.Services.AddScoped<ITeacherLevel, TeacherLevelrepo>();
            builder.Services.AddScoped<ITeacherCode, TeacherCodeRepo>();
            builder.Services.AddScoped<IAffliate, AffliateRepo>();
            builder.Services.AddScoped<ITeacherStudent, TeacherStudentRepo>();
            builder.Services.AddScoped<IUserAffiliate, AffiliateUserRepo>();
            builder.Services.AddScoped<IExam, ExamRepo>();

            builder.Services.AddScoped<IRequestsRepo, RequestsRepo>();
            builder.Services.AddScoped<IExamService, ExamService>();
            builder.Services.AddScoped<IAffiliateService, AffliateService>();
            builder.Services.AddScoped<ITeacherCodeService, TeacherCodeService>();
            builder.Services.AddScoped<ITeacherPlanService, TeacherPlanService>();
            builder.Services.AddScoped<ITeacherDashboardService, TeacherDashboardService>();
            builder.Services.AddScoped<IUserAccessService, UserAccessService>();
            builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
            builder.Services.AddScoped<IAccountService, AccountService>();
            builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
            builder.Services.AddScoped<ICourseService, CourseService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IStudentService, StudentService>();


            // Controllers & Swagger
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddScoped<UserAccessFilter>();
            builder.Services.AddHttpClient<IBunnyStreamService, BunnyStreamService>(client =>
            {
                client.BaseAddress = new Uri("https://video.bunnycdn.com/");
            });
            // CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
            });

            var app = builder.Build();

            // Exception Handling
            app.UseMiddleware<ExceptionMiddleware>();


            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowAll");

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}