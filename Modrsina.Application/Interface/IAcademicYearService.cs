using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface IAcademicYearService
    {
        Task<List<AcademicYearDto>> GetAllAsync();
        Task<AcademicYearDto> CreateAsync(CreateAcademicYearDto dto);
        Task<AcademicYearDto> UpdateAsync(int id, UpdateAcademicYearDto dto);
        Task DeleteAsync(int id);
    }
}
