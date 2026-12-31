using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace Modrsina.Domain.Entities
    {
        public class Exam
        {
            [Key]
            public int Id { get; private set; }

            public Guid PublicId { get; private set; }

            [Required]
            [MaxLength(200)]
            public string Title { get; private set; } = null!;

            [MaxLength(1000)]
            public string? Description { get; private set; }

            public int TotalMarks { get; private set; }

            public int DurationInMinutes { get; private set; }

            public bool IsActive { get; private set; }

            public DateTime CreatedAt { get; private set; }

            public DateTime? UpdatedAt { get; private set; }

            [ForeignKey(nameof(CourseId))]
            public Course Course { get; private set; } = null!;

            public int CourseId { get; private set; }

            protected Exam()
            {
            }

            public Exam(
                string title,
                int durationInMinutes,
                int courseId,
                string? description = null)
            {
                if (string.IsNullOrWhiteSpace(title))
                    throw new ArgumentException("Title is required.");

                if (durationInMinutes <= 0)
                    throw new ArgumentException("Invalid exam duration.");

                if (courseId <= 0)
                    throw new ArgumentException("Invalid course ID.");

                PublicId = Guid.NewGuid();
                Title = title;
                Description = description ?? null;
                TotalMarks = 0;
                DurationInMinutes = durationInMinutes;
                CourseId = courseId;
                IsActive = true;
                CreatedAt = DateTime.UtcNow;
            }

            public void Update(
                string title,
                string? description,
                int totalMarks,
                int durationInMinutes,
                DateTime? startAt,
                DateTime? endAt)
            {
                if (string.IsNullOrWhiteSpace(title))
                    throw new ArgumentException("Title is required.");

                if (totalMarks <= 0 || durationInMinutes <= 0)
                    throw new ArgumentException("Invalid exam settings.");

                if (startAt.HasValue && endAt.HasValue && endAt <= startAt)
                    throw new ArgumentException("End date must be after start date.");

                Title = title.Trim();
                Description = description?.Trim();
                TotalMarks = totalMarks;
                DurationInMinutes = durationInMinutes;
                UpdatedAt = DateTime.UtcNow;
            }

            public void Activate()
            {
                IsActive = true;
                UpdatedAt = DateTime.UtcNow;
            }
            public void UpdateTotalMarks(int Marks)
            {
                TotalMarks = Marks;
            }

            public void UpdateDetails(
                string title,
                string? description,
                int durationInMinutes)
            {
                if (string.IsNullOrWhiteSpace(title))
                    throw new ArgumentException("Title is required.");

                if (durationInMinutes <= 0)
                    throw new ArgumentException("Invalid exam duration.");

                Title = title.Trim();
                Description = description?.Trim();
                DurationInMinutes = durationInMinutes;
                UpdatedAt = DateTime.UtcNow;
            }

            public void Deactivate()
            {
                IsActive = false;
                UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
