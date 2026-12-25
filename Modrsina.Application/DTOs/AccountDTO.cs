using Modrsina.Application.Interface;
using Modrsina.Domain.enums;
namespace Modrsina.Application.DTOs
{
    public class LoginDto
    {
        public string Login { get; set; } = string.Empty; // Email or PhoneNumber
        public string Password { get; set; } = string.Empty;
        public bool RemeberMe { get; set; }
    }

    public class RegisterDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }

    public class RegisterStudentDto : RegisterDto
    {
        public string ParentPhoneNumber { get; set; } = string.Empty;
        public Level level { get; set; }
        public int AcYearId { get; set; }
    }

    public class RegisterTeacherDto : RegisterDto
    {
        public string? AffiliateCode { get; set; }
    }
    public class FirstLoginDto
    {
        public List<TeacherLevelsdto> TeacherLevels { get; set; } = new List<TeacherLevelsdto>();
        public IImageFile Img {  get; set; }
    }
    public class TeacherLevelsdto
    {
        public Level Level { get; set; }
        public int CountOfCourses { get; set; }
    }
    public class LoginResponseDto
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
        public bool? IsFirstLogin { get; set; }
    }
}
