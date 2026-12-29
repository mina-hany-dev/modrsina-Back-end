using System.Linq;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;
using Modrsina.Infrastructure.Repositories;

namespace Modrsina.Tests
{
    public sealed class TestDatabase : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;

        public ModrsinadbContext Context { get; }
        public IUnitOfWork UnitOfWork { get; }
        public IUserRepo Users { get; }
        public ITeacherPlan TeacherPlans { get; }
        public ITeacherLevel TeacherLevels { get; }
        public ITeacherCode TeacherCodes { get; }
        public ITeacherStudent TeacherStudents { get; }
        public IAffliate Affiliates { get; }
        public IUserAffiliate UserAffiliates { get; }
        public IPlan PlanRepository { get; }
        public ICourse Courses { get; }
        public IExam Exams { get; }
        public IQuestionRepo Questions { get; }
        public IRequestsRepo Requests { get; }
        public IExamAttemptRepo ExamAttempts { get; }
        public ICodeCourseRepo CourseCodes { get; }
        public ICourseEnrollmentRepo CourseEnrollments { get; }
        public IVedioRepo Vedios { get; }
        public IAdditionsRepo Additions { get; }
        public ITeacherAdditionRepo TeacherAdditions { get; }
        public IAcYearRepo AcYears { get; }

        public TestDatabase()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ModrsinadbContext>()
                .UseSqlite(_connection)
                .Options;

            Context = new ModrsinadbContext(options);
            Context.Database.EnsureCreated();

            Users = new UserRepo(Context);
            TeacherPlans = new TeacherPlanRepo(Context);
            TeacherLevels = new TeacherLevelrepo(Context);
            TeacherCodes = new TeacherCodeRepo(Context);
            TeacherStudents = new TeacherStudentRepo(Context);
            Affiliates = new AffliateRepo(Context);
            UserAffiliates = new AffiliateUserRepo(Context);
            PlanRepository = new PlanRepo(Context);
            Courses = new CourseRepo(Context);
            Exams = new ExamRepo(Context);
            Questions = new QuestionRepo(Context);
            Requests = new RequestsRepo(Context);
            ExamAttempts = new ExamAttemptRepo(Context);
            CourseCodes = new CodeCourseRepo(Context);
            CourseEnrollments = new CourseEnrollmentRepo(Context);
            Vedios = new VedioRepo(Context);
            Additions = new AdditionsRepo(Context);
            TeacherAdditions = new TeacherAdditionRepo(Context);
            UnitOfWork = new UnitOfWork(Context, Users);
            AcYears = new AcYearRepo(Context);
        }

        public async Task<Teacher> AddTeacherAsync(
            string firstName = "Mona",
            string lastName = "Ali",
            string phone = "01000000001",
            string email = "teacher@modrsina.test",
            string password = "Password1!")
        {
            var teacher = Teacher.Create(
                firstName,
                lastName,
                phone,
                email,
                new Modrsina.Infrastructure.ServiceImplementation.PasswordHasher()
                    .HashPassword(password),
                "EG");

            await Context.users.AddAsync(teacher);
            await Context.SaveChangesAsync();

            return teacher;
        }

        public async Task<Student> AddStudentAsync(
            string firstName = "Sara",
            string lastName = "Adel",
            string phone = "01000000002",
            string email = "student@modrsina.test")
        {
            var acYear = new AcYear("Grade 1", Modrsina.Domain.enums.Level.Primary);
            await Context.Set<AcYear>().AddAsync(acYear);
            await Context.SaveChangesAsync();

            var student = Student.Create(
                firstName,
                lastName,
                phone,
                email,
                "hash",
                "EG",
                "01000000003",
                Modrsina.Domain.enums.Level.Primary,
                acYear.Id);

            await Context.users.AddAsync(student);
            await Context.SaveChangesAsync();

            return student;
        }

        public async Task<UserBase> AddAdminAsync()
        {
            var constructor = typeof(UserBase).GetConstructor(
                System.Reflection.BindingFlags.Instance
                    | System.Reflection.BindingFlags.NonPublic,
                null,
                new[]
                {
                    typeof(string),
                    typeof(string),
                    typeof(string),
                    typeof(Modrsina.Domain.enums.Roles),
                    typeof(string),
                    typeof(string),
                    typeof(string)
                },
                null)!;

            var admin = (UserBase)constructor.Invoke(new object[]
            {
                "Admin",
                "User",
                "01000000010",
                Modrsina.Domain.enums.Roles.Admin,
                "admin@modrsina.test",
                "EG",
                "hash"
            });

            await Context.users.AddAsync(admin);
            await Context.SaveChangesAsync();

            return admin;
        }

        public async Task<Additions> AddAdditionAsync(
            AdditionType additionType = AdditionType.Students,
            int count = 50,
            decimal price = 100)
        {
            var addition = new Additions(count, price, additionType);

            await Context.Additions.AddAsync(addition);
            await Context.SaveChangesAsync();

            return addition;
        }

        public async Task<Plans> AddPlanAsync(
            string title = "Plus",
            decimal price = 300,
            int? durationInDays = 30)
        {
            var plan = Modrsina.Domain.Entities.Plans.Create(
                title,
                5,
                price,
                false,
                false,
                50,
                viewsForEachVedio: 0,
                durationInDays: durationInDays);

            await Context.Plans.AddAsync(plan);
            await Context.SaveChangesAsync();

            return plan;
        }

        public async Task<Plans> AddDefaultPlanAsync()
        {
            var plan = Modrsina.Domain.Entities.Plans.Create(
                "Free",
                1,
                0,
                false,
                false,
                5,
                defaultPlan: true,
                viewsForEachVedio: 0);

            await Context.Plans.AddAsync(plan);
            await Context.SaveChangesAsync();

            return plan;
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }

    public sealed class FakeJwtTokenService : IJwtTokenService
    {
        public int UserId { get; set; }

        public FakeJwtTokenService(int userId)
        {
            UserId = userId;
        }

        public string GenerateAccessToken(UserBase user)
        {
            return "access-token";
        }

        public int GetIdByJwt()
        {
            return UserId;
        }

        public string GenerateRefreshToken()
        {
            return $"refresh-{Guid.NewGuid():N}";
        }

        public string HashRefreshToken(string refreshToken)
        {
            return $"hashed-{refreshToken}";
        }
    }
}
