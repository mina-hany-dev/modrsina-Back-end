using Modrsina.Domain.enums;

namespace Modrsina.Application.DTOs
{
    public class SetCourseClosedDto
    {
        public bool Closed { get; set; }
    }

    public class SetCourseBlockedDto
    {
        public bool Blocked { get; set; }
    }

    public class CourseStudentDto
    {
        public Guid PublicId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public Level Level { get; set; }
        public DateTime EnrolledAt { get; set; }
    }

    public class CourseStudentsDto
    {
        public Guid PublicId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int CountOfStudents { get; set; }
        public int CountOfVideos { get; set; }
        public int CountOfExams { get; set; }
        public List<CourseStudentDto> Students { get; set; } = new List<CourseStudentDto>();
    }
}
