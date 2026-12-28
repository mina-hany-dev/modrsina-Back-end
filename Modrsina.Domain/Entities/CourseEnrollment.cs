using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modrsina.Domain.Entities
{
    public class CourseEnrollment
    {
        [Key]
        public int Id { get; private set; }

        public int CourseId { get; private set; }

        [ForeignKey(nameof(CourseId))]
        public Course Course { get; private set; } = null!;

        public int StudentId { get; private set; }

        [ForeignKey(nameof(StudentId))]
        public Student Student { get; private set; } = null!;

        public DateTime EnrolledAt { get; private set; }

        private CourseEnrollment()
        {
        }

        public static CourseEnrollment Create(int courseId, int studentId)
        {
            if (courseId <= 0)
                throw new ArgumentOutOfRangeException(nameof(courseId));

            if (studentId <= 0)
                throw new ArgumentOutOfRangeException(nameof(studentId));

            return new CourseEnrollment
            {
                CourseId = courseId,
                StudentId = studentId,
                EnrolledAt = DateTime.UtcNow
            };
        }
    }
}
