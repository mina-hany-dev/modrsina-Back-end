using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modrsina.Domain.Entities
{
    public class QuestionOption
    {
        [Key]
        public int Id { get; private set; }

        public string Text { get; private set; } = null!;

        public bool IsCorrect { get; private set; }

        public int QuestionId { get; private set; }

        [ForeignKey(nameof(QuestionId))]
        public Question Question { get; private set; } = null!;

        private QuestionOption()
        {
        }

        public QuestionOption(string text, bool isCorrect = false)
        {
            SetText(text);
            IsCorrect = isCorrect;
        }

        public void SetText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException(
                    "Option text cannot be empty.",
                    nameof(text));

            if (text.Trim().Length > 500)
                throw new ArgumentException(
                    "Option text cannot exceed 500 characters.",
                    nameof(text));

            Text = text.Trim();
        }

        public void SetCorrect(bool isCorrect)
        {
            IsCorrect = isCorrect;
        }
    }
}
