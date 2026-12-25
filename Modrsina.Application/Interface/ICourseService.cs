using Modrsina.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Interface
{
    public interface ICourseService
    {
        Task<int?> AddCourseAsync(AddCourseDto dto);
        Task<List<CourseDto>?> GetCoursesDetailsWithTeacherId(int TeacherId);
    }
}