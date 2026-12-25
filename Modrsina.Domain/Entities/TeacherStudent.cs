using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Domain.Entities
{
    public class TeacherStudent
    {
        public int Id { get; private set; }

        public int TeacherId { get; private set; }
        public Teacher Teacher { get; private set; } = null!;

        public int StudentId { get; private set; }
        public Student Student { get; private set; } = null!;

        public DateTime JoinedAt { get; private set; }

        private TeacherStudent() { }

        private TeacherStudent(int teacherId, int studentId)
        {
            TeacherId = teacherId;
            StudentId = studentId;
            JoinedAt = DateTime.UtcNow;
        }

        public static TeacherStudent Create(int teacherId, int studentId)
        {
            if (teacherId <= 0)
                throw new ArgumentException("Invalid teacher ID.");

            if (studentId <= 0)
                throw new ArgumentException("Invalid student ID.");

            return new TeacherStudent(teacherId, studentId);
        }
    }
}
