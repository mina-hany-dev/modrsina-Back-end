using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;

namespace Modrsina.Domain.Entities
{
    public class ExamAttempt
    {
        [Key]
        public int Id { get; private set; }

        public Guid PublicId { get; private set; }

        public int ExamId { get; private set; }

        [ForeignKey(nameof(ExamId))]
        public Exam Exam { get; private set; } = null!;

        public int StudentId { get; private set; }

        [ForeignKey(nameof(StudentId))]
        public Student Student { get; private set; } = null!;

        public DateTime SubmittedAt { get; private set; }

        public int Score { get; private set; }

        public int TotalMarks { get; private set; }

        public bool IsGraded { get; private set; }

        public ICollection<StudentAnswer> Answers { get; private set; }
            = new List<StudentAnswer>();

        private ExamAttempt()
        {
        }

        public static ExamAttempt Create(
            int examId,
            int studentId,
            int totalMarks)
        {
            if (examId <= 0)
                throw new ArgumentOutOfRangeException(nameof(examId));

            if (studentId <= 0)
                throw new ArgumentOutOfRangeException(nameof(studentId));

            if (totalMarks < 0)
                throw new ArgumentOutOfRangeException(nameof(totalMarks));

            return new ExamAttempt
            {
                PublicId = Guid.NewGuid(),
                ExamId = examId,
                StudentId = studentId,
                SubmittedAt = DateTime.UtcNow,
                TotalMarks = totalMarks,
                Score = 0,
                IsGraded = false
            };
        }

        public StudentAnswer AddAnswer(
            int questionId,
            int? selectedOptionId,
            bool? trueFalseAnswer)
        {
            var answer = StudentAnswer.Create(
                questionId,
                selectedOptionId,
                trueFalseAnswer);

            Answers.Add(answer);

            return answer;
        }

        public void Grade()
        {
            Score = Answers.Sum(x => x.AwardedDegree);
            IsGraded = true;
        }
    }
}
