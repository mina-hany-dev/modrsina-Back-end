using Microsoft.Extensions.Configuration;
using Modrsina.Application.Implementation;
using Modrsina.Application.Implementation.DashboardImplementation;
using Modrsina.Application.Interface;
using Modrsina.Infrastructure.ServiceImplementation;

namespace Modrsina.Tests
{
    public sealed class TestServices
    {
        public TestDatabase Db { get; }
        public FakeJwtTokenService Jwt { get; }
        public TeacherCodeService TeacherCodeService { get; }
        public AffliateService AffiliateService { get; }
        public AccountService AccountService { get; }
        public TeacherPlanService TeacherPlanService { get; }
        public UserService UserService { get; }
        public TeacherDashboardService TeacherDashboardService { get; }
        public CourseService CourseService { get; }
        public CodeCourseService CodeCourseService { get; }
        public ExamService ExamService { get; }
        public StudentService StudentService { get; }
        public TeacherService TeacherService { get; }
        public UserAccessService UserAccessService { get; }
        public FakeFileStorageService FileStorage { get; }
        public FakeBunnyStreamService BunnyStream { get; }
        public IUploadTokenService UploadToken { get; }
        public IExamAttemptTokenService ExamAttemptToken { get; }
        public VideoService VideoService { get; }
        public PurchaseRequestService PurchaseRequestService { get; }
        public WalletService WalletService { get; }
        public AdditionService AdditionService { get; }
        public AcademicYearService AcademicYearService { get; }
        public AdminService AdminService { get; }
        public PlanService PlanService { get; }
        public PasswordResetService PasswordResetService { get; }
        public IPasswordResetTokenService PasswordResetToken { get; }

        public TestServices(TestDatabase db, int userId)
        {
            Db = db;
            Jwt = new FakeJwtTokenService(userId);

            FileStorage = new FakeFileStorageService();

            var tokenConfiguration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["JwtSettings:SecretKey"] = "test-secret-key-for-video-uploads"
                })
                .Build();

            UploadToken = new UploadTokenService(tokenConfiguration);

            ExamAttemptToken = new ExamAttemptTokenService(tokenConfiguration);

            TeacherCodeService = new TeacherCodeService(db.TeacherCodes, db.UnitOfWork);
            AffiliateService = new AffliateService(
                db.Affiliates,
                db.Users,
                db.UnitOfWork,
                db.UserAffiliates);

            AccountService = new AccountService(
                db.UnitOfWork,
                new PasswordHasher(),
                Jwt,
                db.Users,
                db.TeacherLevels,
                db.TeacherPlans,
                db.PlanRepository,
                TeacherCodeService,
                AffiliateService,
                db.AcYears);

            TeacherPlanService = new TeacherPlanService(Jwt, db.TeacherPlans);
            UserService = new UserService(db.Users, Jwt);

            TeacherDashboardService = new TeacherDashboardService(
                db.TeacherLevels,
                db.Affiliates,
                db.Users,
                Jwt,
                db.TeacherCodes,
                UserService,
                TeacherPlanService,
                db.UserAffiliates);

            CourseService = new CourseService(
                db.Users,
                Jwt,
                db.Courses,
                db.UnitOfWork,
                db.TeacherLevels,
                db.Exams,
                db.CourseEnrollments,
                db.Vedios,
                FileStorage);

            PasswordResetToken = new PasswordResetTokenService(tokenConfiguration);

            PasswordResetService = new PasswordResetService(
                db.Users,
                Jwt,
                new PasswordHasher(),
                PasswordResetToken,
                db.UnitOfWork);

            AdminService = new AdminService(
                db.Users,
                Jwt,
                new PasswordHasher(),
                db.UnitOfWork);

            PlanService = new PlanService(
                db.PlanRepository,
                db.Users,
                Jwt,
                db.UnitOfWork);

            CodeCourseService = new CodeCourseService(
                db.CourseCodes,
                db.Courses,
                db.CourseEnrollments,
                db.Users,
                Jwt,
                db.UnitOfWork);

            ExamService = new ExamService(
                db.Questions,
                Jwt,
                db.Exams,
                db.Courses,
                db.UnitOfWork,
                db.Users,
                db.CourseEnrollments,
                db.ExamAttempts,
                ExamAttemptToken);

            StudentService = new StudentService(
                db.UnitOfWork,
                db.TeacherPlans,
                db.TeacherStudents,
                db.Users,
                Jwt,
                db.TeacherCodes,
                TeacherCodeService,
                new PasswordHasher(),
                db.AcYears);

            TeacherService = new TeacherService(
                Jwt,
                db.Users,
                db.TeacherStudents,
                db.TeacherCodes,
                TeacherCodeService,
                db.TeacherLevels,
                new PasswordHasher(),
                FileStorage,
                db.UnitOfWork);

            UserAccessService = new UserAccessService(db.Users);

            BunnyStream = new FakeBunnyStreamService();


            VideoService = new VideoService(
                BunnyStream,
                UploadToken,
                db.Vedios,
                db.Courses,
                db.CourseEnrollments,
                db.Users,
                Jwt,
                db.UnitOfWork);

            PurchaseRequestService = new PurchaseRequestService(
                Jwt,
                db.Users,
                db.Requests,
                db.PlanRepository,
                db.Additions,
                db.TeacherPlans,
                db.TeacherAdditions,
                FileStorage,
                db.UnitOfWork);

            AdditionService = new AdditionService(
                Jwt,
                db.Users,
                db.Additions,
                db.UnitOfWork);

            AcademicYearService = new AcademicYearService(
                Jwt,
                db.Users,
                db.AcYears,
                db.UnitOfWork);

            WalletService = new WalletService(
                Jwt,
                db.Users,
                db.PlanRepository,
                db.Additions,
                db.TeacherPlans,
                db.TeacherAdditions,
                db.UnitOfWork);
        }
    }
}
