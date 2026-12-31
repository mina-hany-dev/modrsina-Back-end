using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Domain.enums;

namespace Modrsina.Application.Implementation
{
    public class AdditionService(
        IJwtTokenService jwtTokenService,
        IUserRepo userRepo,
        IAdditionsRepo additionsRepo,
        IUnitOfWork unitOfWork) : IAdditionService
    {
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IUserRepo _userRepo = userRepo;
        private readonly IAdditionsRepo _additionsRepo = additionsRepo;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<AdditionDto> CreateAsync(AddAdditionDto dto)
        {
            await GetCurrentAdminAsync();

            if (dto.Count <= 0)
                throw new BadRequestException("Count must be greater than zero.");

            if (dto.Price < 0)
                throw new BadRequestException("Price cannot be negative.");

            var addition = new Additions(dto.Count, dto.Price, dto.AdditionType);

            await _additionsRepo.AddAsync(addition);
            await _unitOfWork.SaveChangesAsync();

            return new AdditionDto
            {
                Id = addition.Id,
                Count = addition.Count,
                Price = addition.Price,
                AdditionType = addition.AdditionType
            };
        }

        public async Task<List<AdditionDto>> GetAllAsync()
        {
            await GetCurrentAdminAsync();

            var additions = await _additionsRepo.GetAllAsync();

            return additions.Select(Map).ToList();
        }

        public async Task<AdditionDto> UpdateAsync(UpdateAdditionDto dto)
        {
            await GetCurrentAdminAsync();

            var addition = await _additionsRepo.GetByIdAsync(dto.Id);

            if (addition is null)
                throw new NotFoundException("Addition not found.");

            try
            {
                addition.UpdateDetails(dto.Count, dto.Price, dto.AdditionType);
            }
            catch (ArgumentException ex)
            {
                throw new BadRequestException(ex.Message);
            }

            await _additionsRepo.UpdateAsync(addition);
            await _unitOfWork.SaveChangesAsync();

            return Map(addition);
        }

        public async Task DeleteAsync(int id)
        {
            await GetCurrentAdminAsync();

            var addition = await _additionsRepo.GetByIdAsync(id);

            if (addition is null)
                throw new NotFoundException("Addition not found.");

            await _additionsRepo.DeleteAsync(addition);
            await _unitOfWork.SaveChangesAsync();
        }

        private static AdditionDto Map(Additions addition)
        {
            return new AdditionDto
            {
                Id = addition.Id,
                Count = addition.Count,
                Price = addition.Price,
                AdditionType = addition.AdditionType
            };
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
