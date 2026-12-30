using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;
using Modrsina.Domain.Interfaces;

namespace Modrsina.Application.Implementation
{
    public class AcYearService(IAcYearRepo acYearRepo) : IAcYearService
    {
        public async Task<List<AcYearDto>> GetAllAsync()
        {
            var years = await acYearRepo.GetAllAsync();

            return years
                .Select(x => new AcYearDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Level = x.Level
                })
                .ToList();
        }
    }
}