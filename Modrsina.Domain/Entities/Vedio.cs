using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace Modrsina.Domain.Entities
    {
        public class Vedio
        {
            [Key]
            public int Id { get; private set; }

            public Guid PublicId { get; private set; }

            [Required]
            [MaxLength(200)]
            public string Title { get; private set; } = null!;

            [MaxLength(1000)]
            public string? Description { get; private set; }

            [Required]
            public string VideoId { get; private set; } = null!;

            public int DurationInSeconds { get; private set; }

            public int Order { get; private set; }

            public bool IsActive { get; private set; }

            public int Views { get; private set; }

            public DateTime CreatedAt { get; private set; }

            public DateTime? UpdatedAt { get; private set; }

            [ForeignKey(nameof(CourseId))]
            public Course Course { get; private set; } = null!;

            public int CourseId { get; private set; }

            protected Vedio()
            {
            }

            public Vedio(
                string title,
                string videoUrl,
                int durationInSeconds,
                int order,
                int courseId,
                string? description = null)
            {
                if (string.IsNullOrWhiteSpace(title))
                    throw new ArgumentException("Title is required.");

                if (string.IsNullOrWhiteSpace(videoUrl))
                    throw new ArgumentException("Video URL is required.");

                if (durationInSeconds < 0)
                    throw new ArgumentException("Invalid video duration.");

                if (courseId <= 0)
                    throw new ArgumentException("Invalid course ID.");

                if (order < 0)
                    throw new ArgumentException("Invalid video order.");

                PublicId = Guid.NewGuid();
                Title = title.Trim();
                VideoId = videoUrl.Trim();
                Description = description?.Trim();
                DurationInSeconds = durationInSeconds;
                Order = order;
                CourseId = courseId;
                IsActive = true;
                Views = 0;
                CreatedAt = DateTime.UtcNow;
            }

            public void Update(
                string title,
                string videoUrl,
                int durationInSeconds,
                string? description)
            {
                if (string.IsNullOrWhiteSpace(title))
                    throw new ArgumentException("Title is required.");

                if (string.IsNullOrWhiteSpace(videoUrl))
                    throw new ArgumentException("Video URL is required.");

                if (durationInSeconds <= 0)
                    throw new ArgumentException("Invalid video duration.");

                Title = title.Trim();
                VideoId = videoUrl.Trim();
                DurationInSeconds = durationInSeconds;
                Description = description?.Trim();
                UpdatedAt = DateTime.UtcNow;
            }

            public void SetDuration(int durationInSeconds)
            {
                if (durationInSeconds < 0)
                    throw new ArgumentException("Invalid video duration.");

                DurationInSeconds = durationInSeconds;
                UpdatedAt = DateTime.UtcNow;
            }

            public void ChangeOrder(int order)
            {
                if (order < 0)
                    throw new ArgumentException("Invalid order.");

                Order = order;
                UpdatedAt = DateTime.UtcNow;
            }

            public void Activate()
            {
                IsActive = true;
                UpdatedAt = DateTime.UtcNow;
            }

            public void Deactivate()
            {
                IsActive = false;
                UpdatedAt = DateTime.UtcNow;
            }

            public void UpdateDetails(string title, string? description)
            {
                if (string.IsNullOrWhiteSpace(title))
                    throw new ArgumentException("Title is required.");

                Title = title.Trim();
                Description = description?.Trim();
                UpdatedAt = DateTime.UtcNow;
            }

            public void IncreaseViews()
            {
                Views++;
            }
        }
    }
}
