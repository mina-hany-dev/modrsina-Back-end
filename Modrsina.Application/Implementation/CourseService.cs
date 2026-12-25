using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Application.Mappers;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Implementation
{
    public class CourseService(IUserRepo userRepo,IJwtTokenService jwtTokenService,ICourse course , IUnitOfWork unitOfWork) : ICourseService
    {
        private readonly ICourse _courseRepo = course;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IJwtTokenService _jwtService = jwtTokenService;
        private readonly IUserRepo _userrepo = userRepo;
        public async Task<int?> AddCourseAsync(AddCourseDto dto)
        {
            if (dto == null)
                throw new BadRequestException("Error in Dto");

            string? imgPath = null;

            //if (dto.Img != null)
            //{
            //    imgPath = await _imageService.SaveImageAsync(dto.Img);
            //}

            var userId =  _jwtService.GetIdByJwt();
            var User = await _userrepo.GetByIdAsync(userId);

            if (User == null)
            {
                throw new NotFoundException("User Not Found");
            }
            if(User.Role != Domain.enums.Roles.Teacher)
            {
                throw new ForbiddenException("Not Accessable");
            }


            var course = Course.Create(
                dto.Title,
                dto.Description,
                userId,
                dto.price
            );

            //if (imgPath != null)
            //    course.UpdateImage(imgPath);

            var courseId = await _courseRepo.AddCourseAsync(course);

            await _unitOfWork.SaveChangesAsync();

            return courseId;
        }
        public async Task<List<CourseDto>?> GetCoursesDetailsWithTeacherId(int TeacherId)
        {
            var Courses = await _courseRepo.GetCoursesWithTeacherId(TeacherId);
            return CourseMapper.ToDtoList(Courses);
        }
    }
}