using Modrsina.Application.DTOs;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Mappers
{
    public static class ExamMapper
    {
        public static Examdto ToDto(Exam exam)
        {
            return new Examdto
            {
                Id = exam.Id,
                PublicId = exam.PublicId,
                CourseId = exam.CourseId,
                Title = exam.Title,
                Description = exam.Description,
                TotalMarks = exam.TotalMarks,
                DurationInMinutes = exam.DurationInMinutes,
                IsActive = exam.IsActive,
                CreatedAt = exam.CreatedAt,
                UpdatedAt = exam.UpdatedAt
            };
        }

        public static IEnumerable<Examdto> ToDtoList(
            IEnumerable<Exam> exams)
        {
            return exams.Select(ToDto);
        }
    }
}
