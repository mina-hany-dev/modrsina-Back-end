using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface ICodeCourseService
    {
        Task<List<CourseCodeDto>> CreateAsync(CreateCourseCodesDto dto);
        Task<List<CourseCodeDto>> GetByCourseAsync(Guid coursePublicId);
        Task<CourseCodeDto> DeactivateAsync(int id);
        Task<CourseCodeDto> RedeemAsync(string code);
    }
}
