using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;

namespace Modrsina.Application.Implementation
{
    public class PasswordResetService(
        IUserRepo userRepo,
        IJwtTokenService jwtTokenService,
        IPasswordHasher passwordHasher,
        IPasswordResetTokenService tokenService,
        IUnitOfWork unitOfWork) : IPasswordResetService
    {
        private readonly IUserRepo _userRepo = userRepo;
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IPasswordHasher _passwordHasher = passwordHasher;
        private readonly IPasswordResetTokenService _tokenService = tokenService;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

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
    }
}
