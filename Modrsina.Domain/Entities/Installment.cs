using Modrsina.Domain.enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Domain.Entities
{
    public class Installment
    {
        [Key]
        public int Id { get; private set; }

        public int TeacherPlanId { get; private set; }
        // The subscription this installment belongs to

        public decimal Amount { get; private set; }
        // Installment amount

        public DateTime DueDate { get; private set; }
        // Payment due date

        public DateTime? PaidAt { get; private set; }
        // Payment date

        public State State { get; private set; }
        // pending / paid / overdue

        private Installment() { }

        public Installment(
            int teacherPlanId,
            decimal amount,
            DateTime dueDate)
        {
            TeacherPlanId = teacherPlanId;
            Amount = amount;
            DueDate = dueDate;
            State = State.pending;
        }
    }
}
