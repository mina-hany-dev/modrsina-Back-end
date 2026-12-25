using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;
using Modrsina.Application.Interface.DashboardInterfaces;

namespace Modrsina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly IStudentService _studentService;
        private readonly IUserService _userService;
        private readonly ITeacherDashboardService _teacherDashboardService;

        public AccountController(IAccountService accountService,IUserService userService,ITeacherDashboardService teacherDashboardService, IStudentService studentService)
        {
            _accountService = accountService;
            _userService = userService;
            _teacherDashboardService = teacherDashboardService;
            _studentService = studentService;
        }

        [HttpPost("register/student")]
        public async Task<IActionResult> RegisterStudent(
     [FromBody] RegisterStudentDto dto)
        {


            var result = await _accountService.RegisterStudentAsync(dto);
            return Ok("Created");
        }

        [HttpPost("register/teacher")]
        public async Task<IActionResult> RegisterTeacher(
            [FromBody] RegisterTeacherDto dto)
        {
            var result = await _accountService.RegisterTeacherAsync(dto);
            return Ok("Created");
        }

        [HttpPost("first-login")]
        [Authorize(Roles = "Teacher")]
        [ServiceFilter(typeof(UserAccessFilter))]
        public async Task<IActionResult> FirstLogin([FromBody] FirstLoginDto dto)
        {
            var result = await _accountService.FirstLogin(dto);
            return Ok(result);
        }

        [HttpPost("login")]
        //[ServiceFilter(typeof(UserAccessFilter))]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _accountService.LoginAsync(dto);

            Response.Cookies.Append("refreshToken", result.RefreshToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = result.ExpiresAt,
                    Path = "/"
                });

            return Ok(new
            {
                accessToken = result.AccessToken,
                IsFirstLogin = result.IsFirstLogin,
            });
        }

        [Authorize]
        [HttpGet("me/teacher")]
        public async Task<IActionResult> GetTeacherData()
        {
            try
            {
                var currentUserData = await _teacherDashboardService
                    .GetDashboardTeacherData();

                return Ok(currentUserData);
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = "An unexpected error occurred.",
                        error = ex.Message,
                        ErrorMessaage = ex.ToString()
                    });
            }
        }
        [Authorize]
        [HttpGet("me/teacher/wallet")]
        public async Task<IActionResult> GetWalletData()
        {
            var WalletData = await _teacherDashboardService.GetWalletData();
            return Ok(WalletData);
        }

        [Authorize]
        [HttpGet("me/student")]
        public async Task<IActionResult> GetStudentData()
        {
            var currentUserData = await _userService.GetUserData();
            return Ok(currentUserData);
        }
        // Admin Actions 

        //public async Task<IActionResult> BlockUser(int Id)
        //{
        //    return Ok();
        //}
    }
}
