using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;
using Modrsina.Application.Mappers;
using Modrsina.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Implementation
{
    public class TeacherPlanService(IJwtTokenService jwtTokenService,ITeacherPlan teacherPlan) : ITeacherPlanService
    {
        private readonly ITeacherPlan _teacherPlan = teacherPlan;
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        public async Task<TeacherPlandto> GetTeacherPlan()
        {
            int UserId = _jwtTokenService.GetIdByJwt();
            var TeacherPlan = await _teacherPlan.GetTeacherPlanIdByTeacherId(UserId);
            return TeacherPlanMapper.ToDto(TeacherPlan);
        }
    }
}
