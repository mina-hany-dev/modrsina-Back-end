using System.ComponentModel.DataAnnotations;

namespace Modrsina.Application.DTOs
{
    public class DeleteAccountDto
    {
        [Required]
        [MaxLength(72)]
        public string CurrentPassword { get; set; } = string.Empty;
    }
}