using Modrsina.Domain.enums;

namespace Modrsina.Application.DTOs
{
    public class TeacherProfileDto
    {
        public Guid PublicId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Img { get; set; }
        public bool IsFirstLogin { get; set; }
        public decimal Wallet { get; set; }
    }

    public class UpdateTeacherProfileDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? CurrentPassword { get; set; }
    }

    public class TeacherLevelDto
    {
        public Level Level { get; set; }
        public int CountOfCourses { get; set; }
    }

    public class AddTeacherLevelDto
    {
        public Level Level { get; set; }
    }
}
