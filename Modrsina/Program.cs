using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Modrsina.Application.Implementation;
using Modrsina.Application.Implementation.DashboardImplementation;
using Modrsina.Application.Interface;
using Modrsina.Application.Interface.DashboardInterfaces;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;
using Modrsina.Infrastructure.DependencyInjection;
using Modrsina.Infrastructure.Repositories;
using Modrsina.Infrastructure.ServiceImplementation;
using Modrsina.Infrastructure.Services;
using Modrsina.Filters;
using Modrsina.Middlewares;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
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
            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.AddPolicy("password", context =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 10,
                            Window = TimeSpan.FromMinutes(15)
                        }));

                options.AddPolicy("login", context =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 10,
                            Window = TimeSpan.FromMinutes(5)
                        }));

                options.AddPolicy("register", context =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 5,
                            Window = TimeSpan.FromHours(1)
                        }));
            });

            // Dependency Injection
            builder.Services.AddScoped<IUserRepo, UserRepo>();
            builder.Services.AddScoped<IAcYearRepo, AcYearRepo>();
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
            builder.Services.AddScoped<IExamAttemptRepo, ExamAttemptRepo>();
            builder.Services.AddScoped<ICodeCourseRepo, CodeCourseRepo>();
            builder.Services.AddScoped<ICourseEnrollmentRepo, CourseEnrollmentRepo>();
            builder.Services.AddScoped<IVedioRepo, VedioRepo>();
            builder.Services.AddScoped<IAdditionsRepo, AdditionsRepo>();
            builder.Services.AddScoped<ITeacherAdditionRepo, TeacherAdditionRepo>();

            builder.Services.AddScoped<IQuestionRepo, QuestionRepo>();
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
            builder.Services.AddScoped<ICodeCourseService, CodeCourseService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IStudentService, StudentService>();
            builder.Services.AddScoped<ITeacherService, TeacherService>();
            builder.Services.AddScoped<IVideoService, VideoService>();
            builder.Services.AddScoped<IPurchaseRequestService, PurchaseRequestService>();
            builder.Services.AddScoped<IWalletService, WalletService>();
            builder.Services.AddScoped<IAdditionService, AdditionService>();
            builder.Services.AddScoped<IAcademicYearService, AcademicYearService>();
            builder.Services.AddScoped<IAdminService, AdminService>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IPasswordResetService, PasswordResetService>();
            builder.Services.AddScoped<IPasswordResetTokenService, PasswordResetTokenService>();
            builder.Services.AddScoped<IFileStorageService, FileStorageService>();
            builder.Services.AddScoped<IUploadTokenService, UploadTokenService>();


            // Controllers & Swagger
            builder.Services.AddControllers(options =>
                options.Filters.AddService<DeletedUserFilter>());

            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var message = string.Join(
                        " ",
                        context.ModelState.Values
                            .SelectMany(x => x.Errors)
                            .Select(x => x.ErrorMessage)
                            .Where(x => !string.IsNullOrWhiteSpace(x)));

                    return new ObjectResult(new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        message = string.IsNullOrWhiteSpace(message)
                            ? "The request is not valid."
                            : message
                    })
                    {
                        StatusCode = StatusCodes.Status400BadRequest
                    };
                };
            });
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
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

            builder.Services.AddScoped<UserAccessFilter>();
            builder.Services.AddScoped<DeletedUserFilter>();
            builder.Services.AddScoped<IExamAttemptTokenService, ExamAttemptTokenService>();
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
            app.UseRateLimiter();
            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider
                    .GetRequiredService<ModrsinadbContext>();

                if (context.Database.IsSqlServer())
                    context.Database.Migrate();

                var seederLogger = scope.ServiceProvider
                    .GetRequiredService<ILogger<Program>>();

                try
                {
                    AdminSeeder.SeedAsync(
                            context,
                            scope.ServiceProvider.GetRequiredService<IPasswordHasher>(),
                            app.Configuration,
                            seederLogger)
                        .GetAwaiter()
                        .GetResult();
                }
                catch (Exception ex)
                {
                    seederLogger.LogError(ex, "Seeding the first admin failed.");
                }
            }

            app.Run();
        }
    }
}