using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modrsina.Domain.Entities
{
    public class TeacherPlan
    {
        [Key]
        public int Id { get; private set; }

        public int TeacherId { get; private set; }

        public int PlanId { get; private set; }

        public DateTime StartIn { get; private set; }

        public DateTime ExpaireAt { get; private set; }

        // Storage
        public double CurrentSpace { get; private set; }
        public double Space { get; private set; }

        // Students
        public int CurrentCountOfStudent { get; private set; }
        public int CountOfStudent { get; private set; }

        public bool IsStop { get; private set; }

        // Payment
        public decimal TotalAmount { get; private set; }
        public bool TotalPaid { get; private set; }

        [ForeignKey(nameof(TeacherId))]
        public UserBase User { get; private set; }
        [ForeignKey(nameof(PlanId))]
        public Plans Plans { get; private set; }

        // EF Core
        private TeacherPlan()
        {
        }

        // Factory Method
        public static TeacherPlan Create(
            int teacherId,
            int planId,
            double space,
            int countOfStudent,
            int Days,
            decimal totalAmount = 0)
        {
            ValidateIds(teacherId, planId);
            ValidateSpace(space);
            ValidateStudentCount(countOfStudent);
            ValidateTotalAmount(totalAmount);

            var now = DateTime.UtcNow;

            return new TeacherPlan
            {
                TeacherId = teacherId,
                PlanId = planId,

                StartIn = now,
                ExpaireAt = now.AddDays(Days),

                Space = space,
                CurrentSpace = 0,

                CountOfStudent = countOfStudent,
                CurrentCountOfStudent = 0,

                TotalAmount = totalAmount,
                TotalPaid = totalAmount == 0,

                IsStop = false
            };
        }

        // Subscription Rules

        public bool IsExpired()
        {
            return DateTime.UtcNow >= ExpaireAt;
        }

        public bool IsActive()
        {
            var now = DateTime.UtcNow;

            return !IsStop &&
                   now >= StartIn &&
                   now < ExpaireAt;
        }

        public void Stop()
        {
            IsStop = true;
        }

        public void Resume()
        {
            if (IsExpired())
                throw new InvalidOperationException(
                    "An expired plan cannot be resumed.");

            if (StartIn > DateTime.UtcNow)
                throw new InvalidOperationException(
                    "A plan that has not started cannot be resumed.");

            IsStop = false;
        }

        public void Renew(DateTime newExpaireAt)
        {
            if (IsStop)
                throw new InvalidOperationException(
                    "A stopped plan cannot be renewed.");

            if (newExpaireAt <= ExpaireAt)
                throw new ArgumentException(
                    "New expiration date must be later than the current expiration date.",
                    nameof(newExpaireAt));

            ExpaireAt = newExpaireAt;
        }

        // Storage Rules

        public void UpdateCurrentSpace(double space)
        {
            ValidateNonNegativeSpace(space);

            if (space > Space)
                throw new InvalidOperationException(
                    "Current space cannot exceed the allowed space.");

            CurrentSpace = space;
        }

        public void UpdateSpace(double space)
        {
            ValidateSpace(space);

            if (space < CurrentSpace)
                throw new InvalidOperationException(
                    "Allowed space cannot be less than current used space.");

            Space = space;
        }

        public void IncreaseSpace(double additionalSpace)
        {
            ValidateSpace(additionalSpace);

            Space += additionalSpace;
        }

        // Student Rules

        public void UpdateCurrentCountOfStudent(int count)
        {
            if (count < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(count),
                    "Current student count cannot be negative.");

            if (count > CountOfStudent)
                throw new InvalidOperationException(
                    "Current student count cannot exceed the allowed count.");

            CurrentCountOfStudent = CurrentCountOfStudent + count;
        }
        public void DecreaseCurrentCountOfStudent()
        {
            if (CurrentCountOfStudent > 0)
                CurrentCountOfStudent--;
        }

        public void UpdateCountOfStudent(int count)
        {
            ValidateStudentCount(count);

            if (count < CurrentCountOfStudent)
                throw new InvalidOperationException(
                    "Allowed student count cannot be less than current student count.");

            CountOfStudent = count;
        }

        public void IncreaseStudentLimit(int additionalStudents)
        {
            ValidateStudentCount(additionalStudents);

            CountOfStudent += additionalStudents;
        }

        // Payment Rules

        public void MarkAsFullyPaid()
        {
            TotalPaid = true;
        }

        public void MarkAsNotFullyPaid()
        {
            TotalPaid = false;
        }

        public void UpdateTotalAmount(decimal amount)
        {
            ValidateTotalAmount(amount);

            TotalAmount = amount;

            if (TotalAmount == 0)
                TotalPaid = true;
        }

        // Date Rules

        public void UpdateStartIn(DateTime startIn)
        {
            if (startIn >= ExpaireAt)
                throw new ArgumentException(
                    "Start date must be earlier than expiration date.");

            StartIn = startIn;
        }

        public void UpdateStartInToNow()
        {
            UpdateStartIn(DateTime.UtcNow);
        }

        public void UpdateExpireAt(DateTime expireAt)
        {
            if (expireAt <= StartIn)
                throw new ArgumentException(
                    "Expiration date must be later than start date.");

            ExpaireAt = expireAt;
        }

        // Validation

        private static void ValidateIds(
            int teacherId,
            int planId)
        {
            if (teacherId <= 0)
                throw new ArgumentOutOfRangeException(nameof(teacherId));

            if (planId <= 0)
                throw new ArgumentOutOfRangeException(nameof(planId));
        }

        private static void ValidateSpace(double space)
        {
            if (double.IsNaN(space) ||
                double.IsInfinity(space) ||
                space <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(space),
                    "Space must be greater than zero.");
            }
        }

        private static void ValidateNonNegativeSpace(double space)
        {
            if (double.IsNaN(space) ||
                double.IsInfinity(space) ||
                space < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(space),
                    "Current space cannot be negative.");
            }
        }

        private static void ValidateStudentCount(int count)
        {
            if (count <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(count),
                    "Student count must be greater than zero.");
        }

        private static void ValidateTotalAmount(decimal totalAmount)
        {
            if (totalAmount < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(totalAmount),
                    "Total amount cannot be negative.");
        }
    }
}