using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Modrsina.Domain.enums;

namespace Modrsina.Domain.Entities
{
    public class Course
    {
        [Key]
        public int Id { get; private set; }

        public Guid PublicId { get; private set; }

        public string Title { get; private set; } = null!;

        public string Description { get; private set; } = null!;

        public int TeacherId { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public DateTime LastUpdatedAt { get; private set; }
        public bool IsBlocked { get; private set; }
        public bool Closed { get; private set; }
        public decimal Price { get; private set; }
        public string? ImgPath { get; private set; }
        public Level? Level { get; private set; }

        [ForeignKey(nameof(TeacherId))]
        public Teacher Teacher { get; private set; } = null!;

        private Course()
        {
        }

        public static Course Create(
            string title,
            string description,
            int teacherId,
            decimal price,
            Level? level = null,
            string? ImgLink = null)
        {
            ValidateTitle(title);
            ValidateDescription(description);

            if (teacherId <= 0)
                throw new ArgumentException(
                    "TeacherId must be greater than zero.",
                    nameof(teacherId));

            var now = DateTime.UtcNow;
            CheckPrice(price);

            return new Course
            {
                PublicId = Guid.NewGuid(),
                Title = title,
                Description = description,
                TeacherId = teacherId,
                CreatedAt = now,
                LastUpdatedAt = now,
                IsBlocked = false,
                Closed = false,
                ImgPath = ImgLink,
                Price = price,
                Level = level
            };
        }

        public void UpdateDetails(
            string title,
            string description)
        {
            ValidateTitle(title);
            ValidateDescription(description);

            Title = title.Trim();
            Description = description.Trim();
        }
        public void updateLastUpdate()
        {
            LastUpdatedAt = DateTime.UtcNow;
        }
        private static void ValidateTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException(
                    "Course title is required.",
                    nameof(title));

            if (title.Trim().Length > 200)
                throw new ArgumentException(
                    "Course title cannot exceed 200 characters.",
                    nameof(title));
        }
        public void ToggaleBlock()
        {
            IsBlocked = !IsBlocked;
        }
        public void ToggleClosed()
        {
            Closed = !Closed;
        }

        public void SetClosed(bool closed)
        {
            Closed = closed;
            LastUpdatedAt = DateTime.UtcNow;
        }

        public void SetBlocked(bool blocked)
        {
            IsBlocked = blocked;
            LastUpdatedAt = DateTime.UtcNow;
        }

        public void ChangeImage(string? imgPath)
        {
            ImgPath = imgPath;
            LastUpdatedAt = DateTime.UtcNow;
        }

        public void ChangePrice(decimal NewPrice)
        {
            CheckPrice(NewPrice);
            Price = NewPrice;
        }

        public void ChangeLevel(Level level)
        {
            Level = level;
        }
        private static void CheckPrice(decimal price)
        {
            if(price < 0)
            {
                throw new ArgumentException("Price can NOT be Negative");
            }
        }
        private static void ValidateDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException(
                    "Course description is required.",
                    nameof(description));
        }
    }
}
