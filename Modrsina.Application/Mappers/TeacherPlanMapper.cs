using Modrsina.Application.DTOs;
using Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Mappers
{
    public static class TeacherPlanMapper
    {
        public static TeacherPlandto ToDto(TeacherPlan teacherPlan)
        {
            return new TeacherPlandto
            {
                PlanId = teacherPlan.PlanId,

                StartIn = teacherPlan.StartIn,
                ExpaireAt = teacherPlan.ExpaireAt,

                // Storage
                CurrentSpace = teacherPlan.CurrentSpace,
                Space = teacherPlan.Space,

                // Students
                CurrentCountOfStudent = teacherPlan.CurrentCountOfStudent,
                CountOfStudent = teacherPlan.CountOfStudent,

                IsStop = teacherPlan.IsStop,

                // Payment
                TotalAmount = teacherPlan.TotalAmount,
                TotalPaid = teacherPlan.TotalPaid
            };
        }
    }
}
