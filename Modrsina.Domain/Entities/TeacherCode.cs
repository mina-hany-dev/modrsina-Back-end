using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modrsina.Domain.Entities
{
    public class TeacherCode
    {
        [Key]
        public int Id { get; private set; }
        public string Code { get; private set; } = null!;
        public DateTime? LastActivity { get; private set; }
        public bool IsActive { get; private set; }
        public int CountOfStudent {  get; private set; }
        [ForeignKey(nameof(TeacherId))]
        public Teacher Teacher { get; private set; } = null!;
        public int TeacherId { get; private set; }
        protected TeacherCode()
        {
        }

        public TeacherCode(string code, int teacherId)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Code is required.");

            if (teacherId <= 0)
                throw new ArgumentException("Invalid teacher ID.");

            Code = code.Trim();
            TeacherId = teacherId;
            IsActive = true;
            CountOfStudent = 0;
        }

        public void Activate()
        {
            IsActive = true;
            UpdateActivity();
        }

        public void Deactivate()
        {
            IsActive = false;
            UpdateActivity();
        }

        public void ChangeCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Code is required.");

            Code = code.Trim();
            UpdateActivity();
        }

        public void UpdateActivity()
        {
            LastActivity = DateTime.UtcNow;
        }
        public void IncreaseCountOfStudent()
        {
            CountOfStudent++;
        }
        public void DecreaseCountOfStudent()
        {
            if (CountOfStudent > 0)
                CountOfStudent--;
        }
    }
}
