using Modrsina.Domain.enums;

namespace Modrsina.Application.DTOs
{
    public class TeacherStudentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public Level Level { get; set; }
        public DateTime JoinedAt { get; set; }
    }

    public class TeacherCodeDto
    {
        public string Code { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int CountOfStudent { get; set; }
        public DateTime? LastActivity { get; set; }
    }

    public class SetJoinCodeActiveDto
    {
        public bool IsActive { get; set; }
    }
}
