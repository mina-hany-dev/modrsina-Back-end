using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Application.Mappers;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;

namespace Modrsina.Application.Implementation
{
    public class TeacherService(
        IJwtTokenService jwtTokenService,
        IUserRepo userRepo,
        ITeacherStudent teacherStudent,
        ITeacherCode teacherCode,
        ITeacherCodeService teacherCodeService,
        ITeacherLevel teacherLevel,
        IPasswordHasher passwordHasher,
        IFileStorageService fileStorageService,
        IUnitOfWork unitOfWork) : ITeacherService
    {
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IUserRepo _userRepo = userRepo;
        private readonly ITeacherStudent _teacherStudent = teacherStudent;
        private readonly ITeacherCode _teacherCode = teacherCode;
        private readonly ITeacherCodeService _teacherCodeService = teacherCodeService;
        private readonly ITeacherLevel _teacherLevel = teacherLevel;
        private readonly IPasswordHasher _passwordHasher = passwordHasher;
        private readonly IFileStorageService _fileStorageService = fileStorageService;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<TeacherStudentDto>> GetMyStudentsAsync()
        {
            var teacher = await GetCurrentTeacherAsync();

            var relations = await _teacherStudent
                .GetWithStudentsByTeacherIdAsync(teacher.Id);

            return relations
                .Where(x => x.Student is not null)
                .Select(x => new TeacherStudentDto
                {
                    Id = x.Student.PublicId,
                    Name = $"{x.Student.FirstName} {x.Student.LastName}",
                    PhoneNumber = x.Student.PhoneNumber,
                    Level = x.Student.Level,
                    JoinedAt = x.JoinedAt
                })
                .ToList();
        }

        public async Task<TeacherCodeDto> RotateMyJoinCodeAsync()
        {
            var teacher = await GetCurrentTeacherAsync();

            var teacherCode = await _teacherCode.GetByTeacherIdAsync(teacher.Id);

            if (teacherCode is null)
            {
                await _teacherCodeService.AddCodeAsync(teacher);

                var created = await _teacherCode.GetByTeacherIdAsync(teacher.Id);

                if (created is null)
                    throw new NotFoundException("Teacher code not found.");

                return TeacherCodeMapper.ToDto(created);
            }

            var newCode = await _teacherCodeService.CreateUniqueCodeAsync(teacher);

            teacherCode.ChangeCode(newCode);

            await _teacherCode.UpdateAsync(teacherCode);
            await _unitOfWork.SaveChangesAsync();

            return TeacherCodeMapper.ToDto(teacherCode);
        }

        public async Task<TeacherCodeDto> SetMyJoinCodeActiveAsync(bool isActive)
        {
            var teacher = await GetCurrentTeacherAsync();

            var teacherCode = await _teacherCode.GetByTeacherIdAsync(teacher.Id);

            if (teacherCode is null)
                throw new NotFoundException("Teacher code not found.");

            if (isActive)
                teacherCode.Activate();
            else
                teacherCode.Deactivate();

            await _teacherCode.UpdateAsync(teacherCode);
            await _unitOfWork.SaveChangesAsync();

            return TeacherCodeMapper.ToDto(teacherCode);
        }

        public async Task<TeacherProfileDto> GetMyProfileAsync()
        {
            var teacher = await GetCurrentTeacherAsync();

            return ToProfile(teacher);
        }

        public async Task<TeacherProfileDto> UpdateMyProfileAsync(
            UpdateTeacherProfileDto dto)
        {
            var teacher = await GetCurrentTeacherAsync();

            var email = dto.Email.Trim().ToLowerInvariant();
            var emailChanged = !string.Equals(
                email, teacher.Email, StringComparison.OrdinalIgnoreCase);

            if (emailChanged)
            {
                if (string.IsNullOrEmpty(dto.CurrentPassword) ||
                    !_passwordHasher.CheckPassword(dto.CurrentPassword, teacher.HashPassword))
                {
                    throw new BadRequestException("Current password is incorrect.");
                }

                if (await _userRepo.GetByEmailAsync(email) is not null)
                    throw new ConflictException("Email is already registered.");
            }

            var phoneOwner = await _userRepo.GetByPhoneNumberAsync(dto.PhoneNumber);

            if (phoneOwner is not null && phoneOwner.Id != teacher.Id)
                throw new ConflictException("Phone number is already registered.");

            try
            {
                teacher.UpdateName(dto.FirstName, dto.LastName);
                teacher.UpdatePhoneNumber(dto.PhoneNumber);
                teacher.UpdateEmail(email);
            }
            catch (ArgumentException ex)
            {
                throw new BadRequestException(ex.Message);
            }

            if (emailChanged)
                teacher.UpdateRefreshToken(null, null);

            _userRepo.Update(teacher);
            await _unitOfWork.SaveChangesAsync();

            return ToProfile(teacher);
        }

        public async Task ChangeMyPasswordAsync(ChangePasswordDto dto)
        {
            var teacher = await GetCurrentTeacherAsync();

            if (!_passwordHasher.CheckPassword(dto.CurrentPassword, teacher.HashPassword))
                throw new BadRequestException("Current password is incorrect.");

            if (dto.NewPassword == dto.CurrentPassword)
                throw new BadRequestException("New password must be different.");

            teacher.ChangePassword(_passwordHasher.HashPassword(dto.NewPassword));
            teacher.UpdateRefreshToken(null, null);

            _userRepo.Update(teacher);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<TeacherProfileDto> SetMyAvatarAsync(IImageFile file)
        {
            var teacher = await GetCurrentTeacherAsync();

            if (file is null || file.Length == 0)
                throw new BadRequestException("Please select an image.");

            if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                throw new BadRequestException("The avatar must be an image.");

            var path = await _fileStorageService.SaveAsync(file, "avatars");

            teacher.UpdateImage(path);

            _userRepo.Update(teacher);
            await _unitOfWork.SaveChangesAsync();

            return ToProfile(teacher);
        }

        public async Task<List<TeacherLevelDto>> GetMyLevelsAsync()
        {
            var teacher = await GetCurrentTeacherAsync();

            var levels = await _teacherLevel.GetLevlesByTeacherId(teacher.Id);

            return levels
                .Select(x => new TeacherLevelDto
                {
                    Level = x.Level,
                    CountOfCourses = x.CountOfCourses
                })
                .ToList();
        }

        public async Task<TeacherLevelDto> AddMyLevelAsync(AddTeacherLevelDto dto)
        {
            var teacher = await GetCurrentTeacherAsync();

            if (!Enum.IsDefined(typeof(Domain.enums.Level), dto.Level))
                throw new BadRequestException("Invalid level.");

            var existing = await _teacherLevel
                .GetByTeacherIdAndLevelAsync(teacher.Id, dto.Level);

            if (existing is not null)
                throw new ConflictException("This level is already added.");

            var level = new TeacherLevels(dto.Level, teacher.Id);

            await _teacherLevel.AddAsync(level);
            await _unitOfWork.SaveChangesAsync();

            return new TeacherLevelDto
            {
                Level = level.Level,
                CountOfCourses = level.CountOfCourses
            };
        }

        public async Task RemoveMyLevelAsync(Domain.enums.Level level)
        {
            var teacher = await GetCurrentTeacherAsync();

            var levels = await _teacherLevel.GetLevlesByTeacherId(teacher.Id);

            var match = levels.FirstOrDefault(x => x.Level == level);

            if (match is null)
                throw new NotFoundException("This level is not on your account.");

            if (match.CountOfCourses > 0)
                throw new BadRequestException(
                    "This level still has courses. Delete or move them first.");

            if (levels.Count == 1)
                throw new BadRequestException(
                    "You must keep at least one level.");

            await _teacherLevel.DeleteAsync(match);
            await _unitOfWork.SaveChangesAsync();
        }

        private static TeacherProfileDto ToProfile(Teacher teacher)
        {
            return new TeacherProfileDto
            {
                PublicId = teacher.PublicId,
                FirstName = teacher.FirstName,
                LastName = teacher.LastName,
                Email = teacher.Email,
                PhoneNumber = teacher.PhoneNumber,
                Img = teacher.Img,
                IsFirstLogin = teacher.IsFirstLogin,
                Wallet = teacher.Wallet
            };
        }

        private async Task<Teacher> GetCurrentTeacherAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is not Teacher teacher)
                throw new ForbiddenException("Teacher account required.");

            return teacher;
        }
    }
}
