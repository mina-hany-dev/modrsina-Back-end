using Modrsina.Domain.enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modrsina.Domain.Entities
{
    public class Student : UserBase
    {
        public string ParentPhoneNumber { get; private set; }
        public Level Level { get; private set; }
        [ForeignKey(nameof(AcYearId))]
        public AcYear AcYear { get; private set; }
        public int AcYearId { get; private set; }
        protected Student()
        {
        }

        public Student(
            string firstName,
            string lastName,
            string phoneNumber,
            string email,
            string country,
            string hashPassword,
            Level level,
            int acYearId)
            : base(
                firstName,
                lastName,
                phoneNumber,
                Roles.Student,
                email,
                country,
                hashPassword)
        {
            Level = level;
            AcYearId = acYearId;
        }
        public static Student Create(
            string firstName,
            string lastName,
            string phoneNumber,
            string email,
            string hashPassword,
            string country,
            string parentPhoneNumber,
            Level level,
            int acYearId)
        {
            var student = new Student(
                firstName,
                lastName,
                phoneNumber,
                email,
                country,
                hashPassword,
                level,
                acYearId);

            student.ParentPhoneNumber = parentPhoneNumber;

            return student;
        }
        public void UpdateStudyInfo(
        string parentPhoneNumber,
        Level level,
        int acYearId)
        {
            ParentPhoneNumber = parentPhoneNumber.Trim();
            Level = level;
            AcYearId = acYearId;
        }
    }


}
