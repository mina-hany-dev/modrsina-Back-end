using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;
using Modrsina.Application.Interface.DashboardInterfaces;

namespace Modrsina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherController(
        ITeacherService teacherService,
        ICourseService courseService,
        ITeacherDashboardService teacherDashboardService) : ControllerBase
    {
        private readonly ITeacherService _teacherService = teacherService;
        private readonly ICourseService _courseService = courseService;
        private readonly ITeacherDashboardService _teacherDashboardService = teacherDashboardService;

        [Authorize(Roles = "Teacher")]
        [ServiceFilter(typeof(UserAccessFilter))]
        [HttpGet("students")]
        public async Task<IActionResult> GetMyStudents()
        {
            var students = await _teacherService.GetMyStudentsAsync();
            return Ok(students);
        }

        [Authorize(Roles = "Teacher")]
        [ServiceFilter(typeof(UserAccessFilter))]
        [HttpGet("courses")]
        public async Task<IActionResult> GetMyCourses()
        {
            var courses = await _courseService.GetMyCoursesAsync();
            return Ok(courses);
        }

        [Authorize(Roles = "Teacher")]
        [ServiceFilter(typeof(UserAccessFilter))]
        [HttpGet("wallet")]
        public async Task<IActionResult> GetWallet()
        {
            var wallet = await _teacherDashboardService.GetWalletData();
            return Ok(wallet);
        }

        [Authorize(Roles = "Teacher")]
        [ServiceFilter(typeof(UserAccessFilter))]
        [HttpPost("join-code/rotate")]
        public async Task<IActionResult> RotateJoinCode()
        {
            var code = await _teacherService.RotateMyJoinCodeAsync();
            return Ok(code);
        }

        [Authorize(Roles = "Teacher")]
        [ServiceFilter(typeof(UserAccessFilter))]
        [HttpPut("join-code/active")]
        public async Task<IActionResult> SetJoinCodeActive([FromBody] SetJoinCodeActiveDto dto)
        {
            var code = await _teacherService.SetMyJoinCodeActiveAsync(dto.IsActive);
            return Ok(code);
        }
    }
}
