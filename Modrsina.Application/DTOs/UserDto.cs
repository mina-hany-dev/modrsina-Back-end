using Modrsina.Domain.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.DTOs
{
    public class UserDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Country { get; set; } = null!;
        public DateTime LastActivity { get; set; }
        public Guid PublicId { get; set; }
        public Roles Role { get; set; }

    }
    public class StudentDto : UserDto
    {
        public Level Level {  get; set; }
        public int AcYearId { get;  set; }
        public string ParentPhoneNumber { get; set; } = string.Empty;
    }
    public class TeacherDto : UserDto
    {
        public string? Img { get; set; }
        public bool IsStop { get;  set; }
        public decimal Wallet { get;  set; }
    }
    public class TeacherCodesTypes
    {
        public string AffliateCode { get; set; } = null!;
        public string JoinCode { get; set; } = null!;
    }
}
