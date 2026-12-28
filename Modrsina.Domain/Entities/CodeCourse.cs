using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modrsina.Domain.Entities
{
    public class CodeCourse
    {
        [Key]
        public int Id { get; private set; }

        public string Code { get; private set; } = null!;

        public int CourseId { get; private set; }

        public bool IsActive { get; private set; }

        public bool Used { get; private set; }

        public DateTime? UsedAt { get; private set; }

        public int? UsedByStudentId { get; private set; }

        [ForeignKey(nameof(CourseId))]
        public Course Course { get; private set; } = null!;

        // EF Core
        private CodeCourse()
        {
        }

        // Factory Method
        public static CodeCourse Create(
            string code,
            int courseId)
        {
            ValidateCode(code);
            ValidateCourseId(courseId);

            return new CodeCourse
            {
                Code = code.Trim(),
                CourseId = courseId,
                IsActive = false,
                Used = false,
                UsedAt = null
            };
        }

        // Business Rules
        public void Redeem(int studentId)
        {
            if (!IsActive)
            {
                throw new InvalidOperationException(
                    "This code is not active.");
            }

            if (Used)
            {
                throw new InvalidOperationException(
                    "This code has already been used.");
            }

            if (studentId <= 0)
                throw new ArgumentException(
                    "Invalid student ID.",
                    nameof(studentId));

            Used = true;
            UsedAt = DateTime.UtcNow;
            UsedByStudentId = studentId;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void Activate()
        {
            if (Used)
            {
                throw new InvalidOperationException(
                    "A used code cannot be activated again.");
            }

            IsActive = true;
        }

        private static void ValidateCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException(
                    "Code is required.",
                    nameof(code));
            }

            if (code.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "Code cannot exceed 100 characters.",
                    nameof(code));
            }
        }

        private static void ValidateCourseId(int courseId)
        {
            if (courseId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(courseId),
                    "CourseId must be greater than zero.");
            }
        }
    }
}