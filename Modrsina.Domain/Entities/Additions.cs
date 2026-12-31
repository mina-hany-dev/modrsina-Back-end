
using System.ComponentModel.DataAnnotations;
using Modrsina.Domain.enums;

namespace Modrsina.Domain.Entities
{
    public class Additions
    {
        [Key]
        public int Id { get; private set; }

        public int Count { get; private set; }
        // Number of additions purchased

        public decimal Price { get; private set; }
        // Price per addition

        public AdditionType AdditionType { get; private set; }
        // Type of addition
        // Example: StudentsCount / Storage / ...

        public DateTime CreatedAt { get; private set; }
        // Addition creation date

        private Additions() { }

        public Additions(
            int count,
            decimal price,
            AdditionType additionType)
        {
            if (count <= 0)
                throw new ArgumentException("Count must be greater than zero.");

            if (price < 0)
                throw new ArgumentException("Price cannot be negative.");

            Count = count;
            Price = price;
            AdditionType = additionType;
            CreatedAt = DateTime.UtcNow;
        }

        public void UpdatePrice(decimal price)
        {
            if (price < 0)
                throw new ArgumentException("Price cannot be negative.");

            Price = price;
        }

        public void UpdateDetails(int count, decimal price, AdditionType additionType)
        {
            if (count <= 0)
                throw new ArgumentException("Count must be greater than zero.");

            if (price < 0)
                throw new ArgumentException("Price cannot be negative.");

            Count = count;
            Price = price;
            AdditionType = additionType;
        }
    }
}
