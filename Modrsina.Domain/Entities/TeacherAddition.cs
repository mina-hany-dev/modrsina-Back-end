
using System;
using System.ComponentModel.DataAnnotations;

namespace Modrsina.Domain.Entities
{
    public class TeacherAddition
    {
        [Key]
        public int Id { get; private set; }

        public int TeacherPlanId { get; private set; }
        // The subscription that owns this addition

        public int AdditionId { get; private set; }
        // The purchased addition

        public int Count { get; private set; }
        // Number of purchased additions

        public decimal Price { get; private set; }
        // Price at purchase time

        public DateTime CreatedAt { get; private set; }
        // Purchase date

        public TeacherPlan TeacherPlan { get; private set; } = null!;
        // Related teacher subscription

        public Additions Addition { get; private set; } = null!;
        // Related addition definition

        private TeacherAddition() { }

        public TeacherAddition(
            int teacherPlanId,
            int additionId,
            int count,
            decimal price)
        {
            if (teacherPlanId <= 0)
                throw new ArgumentException("Invalid TeacherPlanId");

            if (additionId <= 0)
                throw new ArgumentException("Invalid AdditionId");

            if (count <= 0)
                throw new ArgumentException("Count must be greater than zero");

            if (price < 0)
                throw new ArgumentException("Price cannot be negative");

            TeacherPlanId = teacherPlanId;
            AdditionId = additionId;
            Count = count;
            Price = price;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
