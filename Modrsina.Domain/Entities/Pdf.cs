using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modrsina.Domain.Entities
{
    public class Pdf
    {
        [Key]
        public int Id { get; private set; }

        public int CourseId { get; private set; }

        public string Title { get; private set; } = null!;

        public string? Description { get; private set; }
        public DateTime UploadAt { get; private set; }

        // Space in MB
        public decimal Space { get; private set; }

        public bool IsActive { get; private set; }
        [ForeignKey(nameof(CourseId))]
        public Course Course { get; private set; }

        // EF Core
        private Pdf() { }

        private Pdf(
            int courseId,
            string title,
            string? description,
            decimal space)
        {
            CourseId = courseId;
            Title = title;
            Description = description;
            Space = space;
            IsActive = true;
            UploadAt = DateTime.UtcNow;
        }

        public static Pdf Create(
            int courseId,
            string title,
            string? description,
            decimal space)
        {
            if (courseId <= 0)
                throw new ArgumentException("Invalid CourseId.");

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required.");

            if (title.Length > 150)
                throw new ArgumentException("Title cannot exceed 150 characters.");

            if (description?.Length > 1000)
                throw new ArgumentException("Description cannot exceed 1000 characters.");

            if (space <= 0)
                throw new ArgumentException("Space must be greater than zero.");

            return new Pdf(
                courseId,
                title.Trim(),
                description?.Trim(),
                space);
        }

        public void UpdateInfo(string title, string? description)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required.");

            if (title.Length > 150)
                throw new ArgumentException("Title cannot exceed 150 characters.");

            if (description?.Length > 1000)
                throw new ArgumentException("Description cannot exceed 1000 characters.");

            Title = title.Trim();
            Description = description?.Trim();
        }

        public void UpdateSpace(decimal space)
        {
            if (space <= 0)
                throw new ArgumentException("Space must be greater than zero.");

            Space = space;
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
