using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;

namespace Modrsina.Infrastructure.Data
{
    public class ModrsinadbContext : DbContext 
    {
        public ModrsinadbContext(DbContextOptions<ModrsinadbContext> options) 
            : base(options){}
        public DbSet<AcYear> AcYear { get; set; }
        public DbSet<UserBase> users { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> students { get; set; }
        public DbSet<TeacherCode> TeacherCodes { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Vedio> Vedio { get; set; }
        public DbSet<Exam> Exam { get; set; }
        public DbSet<Plans> Plans { get; set; }
        public DbSet<TeacherPlan> TeacherPlans { get; set; }
        public DbSet<TeacherLevels> TeacherLevels { get; set; }
        public DbSet<Affiliate> affiliates { get; set; }
        public DbSet<TeacherStudent> TeacherStudents { get; set; }
        public DbSet<UserAffiliate> userAffiliates { get; set; }
        public DbSet<Question> questions { get; set; }
        public DbSet<QuestionOption> QuestionOptions { get; set; }
        public DbSet<ExamAttempt> ExamAttempts { get; set; }
        public DbSet<StudentAnswer> StudentAnswers { get; set; }
        public DbSet<CodeCourse> CourseCodes { get; set; }
        public DbSet<CourseEnrollment> CourseEnrollments { get; set; }
        public DbSet<Requests> Requests { get; set; }
        public DbSet<Additions> Additions { get; set; }
        public DbSet<TeacherAddition> TeacherAdditions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<UserBase>()
        .HasIndex(u => u.PublicId)
        .IsUnique();

            //UserAffiliate
            modelBuilder.Entity<UserAffiliate>()
    .HasOne(x => x.UserBase)
    .WithMany()
    .HasForeignKey(x => x.OldUserId)
    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserAffiliate>()
                .HasOne(x => x.Teacher)
                .WithMany()
                .HasForeignKey(x => x.NewTeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserAffiliate>()
                .HasIndex(x => x.NewTeacherId)
                .IsUnique();

            modelBuilder.Entity<ExamAttempt>()
                .HasOne(x => x.Student)
                .WithMany()
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentAnswer>()
                .HasOne(x => x.Question)
                .WithMany()
                .HasForeignKey(x => x.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CourseEnrollment>()
                .HasOne(x => x.Student)
                .WithMany()
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}