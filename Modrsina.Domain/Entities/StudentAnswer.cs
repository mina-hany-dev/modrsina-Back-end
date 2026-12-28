using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Modrsina.Domain.enums;

namespace Modrsina.Domain.Entities
{
    public class StudentAnswer
    {
        [Key]
        public int Id { get; private set; }

        public int AttemptId { get; private set; }

        [ForeignKey(nameof(AttemptId))]
        public ExamAttempt Attempt { get; private set; } = null!;

        public int QuestionId { get; private set; }

        [ForeignKey(nameof(QuestionId))]
        public Question Question { get; private set; } = null!;

        public int? SelectedOptionId { get; private set; }

        public bool? TrueFalseAnswer { get; private set; }

        public bool IsCorrect { get; private set; }

        public int AwardedDegree { get; private set; }

        private StudentAnswer()
        {
        }

        public static StudentAnswer Create(
            int questionId,
            int? selectedOptionId,
            bool? trueFalseAnswer)
        {
            if (questionId <= 0)
                throw new ArgumentOutOfRangeException(nameof(questionId));

            return new StudentAnswer
            {
                QuestionId = questionId,
                SelectedOptionId = selectedOptionId,
                TrueFalseAnswer = trueFalseAnswer,
                IsCorrect = false,
                AwardedDegree = 0
            };
        }

        public void Grade(Question question)
        {
            if (question is null)
                throw new ArgumentNullException(nameof(question));

            var isCorrect = question.QuestionType switch
            {
                QuestionType.MCQ =>
                    SelectedOptionId.HasValue &&
                    question.Options.Any(x =>
                        x.Id == SelectedOptionId.Value &&
                        x.IsCorrect),
                QuestionType.TF =>
                    TrueFalseAnswer.HasValue &&
                    question.CorrectAnswer == TrueFalseAnswer.Value,
                _ => false
            };

            IsCorrect = isCorrect;
            AwardedDegree = isCorrect ? question.QuestionDegree : 0;
        }
    }
}
