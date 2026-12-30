using System.ComponentModel.DataAnnotations;

namespace Modrsina.Application.DTOs
{
    public class RemoveTeacherDto
    {
        [Required]
        [MaxLength(72)]
        public string CurrentPassword { get; set; } = string.Empty;
    }
}