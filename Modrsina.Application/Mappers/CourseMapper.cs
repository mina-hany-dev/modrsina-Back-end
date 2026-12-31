using Modrsina.Application.DTOs;
using Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Mappers
{
    public static class CourseMapper
    {
        public static CourseDto ToDto(Course course)
        {
            return new CourseDto
            {
                Id = course.Id,
                Closed = course.Closed,
                CreatedAt = course.CreatedAt,
                ImgPath = course.ImgPath,
                IsBlocked = course.IsBlocked,
                LastUpdatedAt = course.LastUpdatedAt,
                price = course.Price,
                PublicId = course.PublicId,
                Title = course.Title,
                Description = course.Description
            };
        }

        public static List<CourseDto> ToDtoList(
            IEnumerable<Course> courses)
        {
            return courses.Select(ToDto).ToList();
        }
    }
}
