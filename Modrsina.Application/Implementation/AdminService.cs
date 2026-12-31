using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Domain.enums;

namespace Modrsina.Application.Implementation
{
    public class AdminService(
        IUserRepo userRepo,
        IJwtTokenService jwtTokenService,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork) : IAdminService
    {
        private readonly IUserRepo _userRepo = userRepo;
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IPasswordHasher _passwordHasher = passwordHasher;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<AdminDto> GetMeAsync()
        {
            var admin = await GetCurrentAdminAsync();

            return Map(admin);
        }

        public async Task<AdminDto> CreateAsync(CreateAdminDto dto)
        {
            await GetCurrentAdminAsync();

            if (string.IsNullOrWhiteSpace(dto.FirstName) ||
                string.IsNullOrWhiteSpace(dto.LastName))
            {
                throw new BadRequestException("First and last name are required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Email) &&
                string.IsNullOrWhiteSpace(dto.PhoneNumber))
            {
                throw new BadRequestException("An email or a phone number is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 8)
                throw new BadRequestException("The password must be at least 8 characters.");

            await EnsureLoginIsFreeAsync(dto.Email, dto.PhoneNumber);

            var admin = UserBase.CreateAdmin(
                dto.FirstName.Trim(),
                dto.LastName.Trim(),
                dto.PhoneNumber.Trim(),
                dto.Email.Trim(),
                string.IsNullOrWhiteSpace(dto.Country) ? "EG" : dto.Country.Trim(),
                _passwordHasher.HashPassword(dto.Password));

            await _userRepo.AddAsync(admin);
            await _unitOfWork.SaveChangesAsync();

            return Map(admin);
        }

        public async Task<AdminDto> ChangeCredentialsAsync(
            ChangeAdminCredentialsDto dto)
        {
            var admin = await GetCurrentAdminAsync();

            if (!_passwordHasher.CheckPassword(dto.CurrentPassword, admin.HashPassword))
                throw new ForbiddenException("The current password is wrong.");

            if (string.IsNullOrWhiteSpace(dto.Email) &&
                string.IsNullOrWhiteSpace(dto.PhoneNumber))
            {
                throw new BadRequestException("An email or a phone number is required.");
            }

            await EnsureLoginIsFreeAsync(dto.Email, dto.PhoneNumber, admin.Id);

            try
            {
                if (!string.IsNullOrWhiteSpace(dto.Email))
                    admin.UpdateEmail(dto.Email.Trim());

                if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
                    admin.UpdatePhoneNumber(dto.PhoneNumber.Trim());
            }
            catch (ArgumentException ex)
            {
                throw new BadRequestException(ex.Message);
            }

            if (!string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                if (dto.NewPassword.Length < 8)
                    throw new BadRequestException(
                        "The password must be at least 8 characters.");

                admin.ChangePassword(_passwordHasher.HashPassword(dto.NewPassword));
            }

            _userRepo.Update(admin);
            await _unitOfWork.SaveChangesAsync();

            return Map(admin);
        }

        private async Task<UserBase> GetCurrentAdminAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is null || user.Role != Roles.Admin)
                throw new ForbiddenException("Admin account required.");

            return user;
        }

        private async Task EnsureLoginIsFreeAsync(
            string? email,
            string? phoneNumber,
            int currentUserId = 0)
        {
            if (!string.IsNullOrWhiteSpace(email))
            {
                var owner = await _userRepo.GetByEmailAsync(email.Trim());

                if (owner is not null && owner.Id != currentUserId)
                    throw new ConflictException("This email is already used.");
            }

            if (!string.IsNullOrWhiteSpace(phoneNumber))
            {
                var owner = await _userRepo.GetByPhoneNumberAsync(phoneNumber.Trim());

                if (owner is not null && owner.Id != currentUserId)
                    throw new ConflictException("This phone number is already used.");
            }
        }

        private static AdminDto Map(UserBase admin)
        {
            return new AdminDto
            {
                PublicId = admin.PublicId,
                FirstName = admin.FirstName,
                LastName = admin.LastName,
                Email = admin.Email,
                PhoneNumber = admin.PhoneNumber
            };
        }
    }
}
