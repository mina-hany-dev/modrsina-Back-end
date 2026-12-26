using System.ComponentModel.DataAnnotations;
using Modrsina.Domain.enums;

namespace Modrsina.Application.DTOs
{
    public class UpdateStudentProfileDto
    {
        [Required, MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(120)]
        public string Email { get; set; } = string.Empty;

        [Required, RegularExpression(@"^01[0125][0-9]{8}$")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required, RegularExpression(@"^01[0125][0-9]{8}$")]
        public string ParentPhoneNumber { get; set; } = string.Empty;

        [EnumDataType(typeof(Level))]
        public Level Level { get; set; }

        [Range(1, int.MaxValue)]
        public int AcYearId { get; set; }

        public string? CurrentPassword { get; set; }
    }
}