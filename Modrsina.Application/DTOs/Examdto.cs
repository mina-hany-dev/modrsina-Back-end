using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.DTOs
{
    public class Examdto
    {
        public Guid PublicId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int TotalMarks { get;  set; }
        public int DurationInMinutes { get;  set; }
        public bool IsActive { get;  set; }
        public DateTime CreatedAt { get;  set; }
        public DateTime? UpdatedAt { get;  set; }
    }
    public class AddExamDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get;  set; }
        public int DurationInMinutes { get; set; }
        public int CourseId { get; set; }
    }
}
