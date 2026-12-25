
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modrsina.Domain.Entities
{
    public class Affiliate
    {
        [Key]
        public int Id { get; private set; }
        public int UserId { get; private set; }
        public string Code { get; private set; } = string.Empty;
        public int Percentage { get; private set; }

        [ForeignKey(nameof(UserId))]
        public UserBase User { get; private set; } = null!;

        // EF Core
        private Affiliate()
        {
        }

        public Affiliate(int userId, string code, int percentage)
        {
            if (userId <= 0)
                throw new ArgumentOutOfRangeException(nameof(userId));

            ValidateCode(code);
            ValidatePercentage(percentage);

            UserId = userId;
            Code = code.Trim();
            Percentage = percentage;
        }

        public void UpdatePercentage(int percentage)
        {
            ValidatePercentage(percentage);
            Percentage = percentage;
        }
        public void UpdateCode(string code)
        {
            ValidateCode(code);
            Code = code.Trim();
        }

        private static void ValidateCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException(
                    "Affiliate code cannot be empty.",
                    nameof(code));
        }

        private static void ValidatePercentage(int percentage)
        {
            if (percentage < 0 || percentage > 100)
                throw new ArgumentOutOfRangeException(
                    nameof(percentage),
                    "Percentage must be between 0 and 100.");
        }
    }
}
