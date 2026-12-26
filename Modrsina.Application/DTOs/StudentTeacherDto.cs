namespace Modrsina.Application.DTOs
{
    public class StudentTeacherDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Avatar { get; set; }
    }
}