using Modrsina.Application.Interface;
using Modrsina.Domain.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.DTOs
{
    public class CourseDto
    {
        public Guid PublicId { get;  set; }
        public string Title { get;  set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdatedAt { get; set; }
        public bool IsBlocked { get; set; }
        public bool Closed { get; set; }
        public string? ImgPath { get; set; }
        public decimal price { get; set; }
    }
    public class UpdateCourseDto
    {
        public Guid PublicId { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal price { get; set; }
    }

    public class CourseCodeDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool Used { get; set; }
        public DateTime? UsedAt { get; set; }
    }

    public class CreateCourseCodesDto
    {
        public Guid CoursePublicId { get; set; }
        public int Count { get; set; }
    }

    public class AddCourseDto
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal price { get; set; }
        public Level? Level { get; set; }
        public IImageFile? Img { get; set; }
    }
}
