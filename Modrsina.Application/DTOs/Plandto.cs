using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.DTOs
{
    public class Plandto
    {

    }
    public class TeacherPlandto
    {
        public int PlanId { get; set; }

        public DateTime StartIn { get; set; }

        public DateTime ExpaireAt { get; set; }

        // Storage
        public double CurrentSpace { get; set; }
        public double Space { get; set; }

        // Students
        public int CurrentCountOfStudent { get; set; }
        public int CountOfStudent { get; set; }

        public bool IsStop { get; set; }

        // Payment
        public decimal TotalAmount { get; set; }
        public bool TotalPaid { get; set; }
    }
}
