
using Modrsina.Domain.enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modrsina.Domain.Entities
{
    public class TeacherLevels
    {
        [Key]
        public int Id { get; private set; }

        public Level Level { get; private set; }
        public int CountOfCourses { get; private set; }

        public int TeacherId { get; private set; }
        [ForeignKey(nameof(TeacherId))]
        public Teacher Teacher { get; private set; } = null!;

        private TeacherLevels()
        {
        }

        public TeacherLevels(Level level,int TeacherId)
        {
            SetLevel(level);
            this.TeacherId = TeacherId;
            CountOfCourses = 0;
        }

        public void ChangeLevel(Level level)
        {
            SetLevel(level);
        }
        public void IncreaseCountOfCourses()
        {
            CountOfCourses++;
        }

        public void DecreaseCountOfCourses()
        {
            if (CountOfCourses > 0)
                CountOfCourses--;
        }

        private void SetLevel(Level level)
        {
            if (!Enum.IsDefined(typeof(Level), level))
            {
                throw new ArgumentException(
                    "Invalid level.", nameof(level));
            }

            Level = level;
        }
    }
}
