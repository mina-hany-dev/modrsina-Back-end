using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Domain.enums;

namespace Modrsina.Application.Implementation
{
    public class AcademicYearService(
        IJwtTokenService jwtTokenService,
        IUserRepo userRepo,
        IAcYearRepo acYearRepo,
        IUnitOfWork unitOfWork) : IAcademicYearService
    {
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IUserRepo _userRepo = userRepo;
        private readonly IAcYearRepo _acYearRepo = acYearRepo;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<AcademicYearDto>> GetAllAsync()
        {
            var acYears = await _acYearRepo.GetAllAsync();

            return acYears
                .Select(Map)
                .ToList();
        }

        public async Task<AcademicYearDto> CreateAsync(CreateAcademicYearDto dto)
        {
            await GetCurrentAdminAsync();

            var acYear = BuildAcYear(dto.Title, dto.Level);

            await _acYearRepo.AddAsync(acYear);
            await _unitOfWork.SaveChangesAsync();

            return Map(acYear);
        }

        public async Task<AcademicYearDto> UpdateAsync(
            int id,
            UpdateAcademicYearDto dto)
        {
            await GetCurrentAdminAsync();

            var acYear = await _acYearRepo.GetByIdAsync(id);

            if (acYear is null)
                throw new NotFoundException("Academic year not found.");

            try
            {
                acYear.UpdateName(dto.Title);
                acYear.UpdateLevel(dto.Level);
            }
            catch (ArgumentException ex)
            {
                throw new BadRequestException(ex.Message);
            }

            _acYearRepo.Update(acYear);
            await _unitOfWork.SaveChangesAsync();

            return Map(acYear);
        }

        public async Task DeleteAsync(int id)
        {
            await GetCurrentAdminAsync();

            var acYear = await _acYearRepo.GetByIdAsync(id);

            if (acYear is null)
                throw new NotFoundException("Academic year not found.");

            if (await _acYearRepo.HasStudentsAsync(id))
                throw new ConflictException(
                    "Academic year is used by students and cannot be deleted.");

            _acYearRepo.Delete(acYear);
            await _unitOfWork.SaveChangesAsync();
        }

        private static AcademicYearDto Map(AcYear acYear)
        {
            return new AcademicYearDto
            {
                Id = acYear.Id,
                Title = acYear.Title,
                Level = acYear.Level
            };
        }

        private static AcYear BuildAcYear(string title, Level level)
        {
            try
            {
                return new AcYear(title, level);
            }
            catch (ArgumentException ex)
            {
                throw new BadRequestException(ex.Message);
            }
        }

        private async Task GetCurrentAdminAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is null || user.Role != Roles.Admin)
                throw new ForbiddenException("Admin account required.");
        }
    }
}
