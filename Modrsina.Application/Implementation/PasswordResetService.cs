using System.Security.Cryptography;
using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Domain.enums;

namespace Modrsina.Application.Implementation
{
    public class PasswordResetService(
        IUserRepo userRepo,
        IJwtTokenService jwtTokenService,
        IPasswordHasher passwordHasher,
        IPasswordResetTokenService tokenService,
        IUnitOfWork unitOfWork) : IPasswordResetService
    {
        private const string Alphabet =
            "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789";

        private const int PasswordLength = 14;

        private readonly IUserRepo _userRepo = userRepo;
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IPasswordHasher _passwordHasher = passwordHasher;
        private readonly IPasswordResetTokenService _tokenService = tokenService;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<TemporaryPasswordDto> IssueTemporaryPasswordAsync(
            Guid teacherPublicId)
        {
            await GetCurrentAdminAsync();

            var teacherId = await _userRepo.GetIdByPublicId(teacherPublicId);

            if (teacherId is null)
                throw new NotFoundException("Teacher not found.");

            var user = await _userRepo.GetByIdAsync(teacherId.Value);

            if (user is not Teacher teacher)
                throw new NotFoundException("Teacher not found.");

            var temporaryPassword = GeneratePassword();

            teacher.ChangePassword(_passwordHasher.HashPassword(temporaryPassword));
            teacher.RequirePasswordChange();
            teacher.UpdateRefreshToken(null, null);

            _userRepo.Update(teacher);
            await _unitOfWork.SaveChangesAsync();

            return new TemporaryPasswordDto
            {
                TemporaryPassword = temporaryPassword,
                MustChangePassword = true
            };
        }

        public async Task ConfirmAsync(ConfirmPasswordResetDto dto)
        {
            var ticket = _tokenService.Read(dto.Token);

            if (ticket is null)
                throw new BadRequestException("This reset link is not valid.");

            if (ticket.ExpiresAt <= DateTimeOffset.UtcNow)
                throw new BadRequestException("This reset link has expired.");

            var user = await _userRepo.GetByIdAsync(ticket.UserId);

            if (user is null)
                throw new BadRequestException("This reset link is not valid.");

            if (PasswordResetFingerprint.Of(user.HashPassword) !=
                ticket.PasswordFingerprint)
            {
                throw new BadRequestException("This reset link was already used.");
            }

            if (string.IsNullOrWhiteSpace(dto.NewPassword) ||
                dto.NewPassword.Length < 8)
            {
                throw new BadRequestException(
                    "The password must be at least 8 characters.");
            }

            user.ChangePassword(_passwordHasher.HashPassword(dto.NewPassword));
            user.UpdateRefreshToken(null, null);

            _userRepo.Update(user);
            await _unitOfWork.SaveChangesAsync();
        }

        private async Task GetCurrentAdminAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is null || user.Role != Roles.Admin)
                throw new ForbiddenException("Admin account required.");
        }

        private static string GeneratePassword()
        {
            var password = new char[PasswordLength];

            for (var index = 0; index < PasswordLength; index++)
            {
                password[index] = Alphabet[
                    RandomNumberGenerator.GetInt32(Alphabet.Length)];
            }

            return new string(password);
        }
    }
}
