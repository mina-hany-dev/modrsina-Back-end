using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;

public class AccountService : IAccountService
{
    private const int TeacherAffiliatePercentage = 10;
    private const int DefaultPlanDays = 7;

    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUserRepo _userRepo;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ITeacherLevel _teacherLevel;
    private readonly ITeacherPlan _TeacherPlan;
    private readonly IPlan _plan;
    private readonly ITeacherCodeService _teacherCodeService;
    private readonly IAffiliateService _affiliateService;
    private readonly IAcYearRepo _acYearRepo;


    public AccountService(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IUserRepo userrepo,
        ITeacherLevel teacherLevel,
        ITeacherPlan teacherPlan,
        IPlan plan,
        ITeacherCodeService teacherCodeService,
        IAffiliateService affiliateService,
        IAcYearRepo acYearRepo)
    {
        _unitOfWork = unitOfWork;
        _userRepo = userrepo;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _teacherLevel = teacherLevel;
        _TeacherPlan = teacherPlan;
        _plan = plan;
        _teacherCodeService = teacherCodeService;
        _affiliateService = affiliateService;
        _acYearRepo = acYearRepo;
    }

    public async Task<bool> RegisterStudentAsync(RegisterStudentDto dto)
    {
        var acYearExists =
            await _acYearRepo.ExistsAsync(dto.AcYearId, dto.level);

        if (!acYearExists)
            throw new BadRequestException(
                "Academic year is not valid for the selected level.");

        return await RegisterAsync(
            dto,
            hash => Student.Create(
                dto.FirstName,
                dto.LastName,
                dto.PhoneNumber,
                dto.Email,
                hash,
                dto.Country,
                dto.ParentPhoneNumber,
                dto.level,
                dto.AcYearId));
    }

    public Task<bool> RegisterTeacherAsync(RegisterTeacherDto dto)
    {
        return RegisterAsync(
            dto,
            hash => Teacher.Create(
                dto.FirstName,
                dto.LastName,
                dto.PhoneNumber,
                dto.Email,
                hash,
                dto.Country));
    }

    private async Task<bool> RegisterAsync(
     RegisterDto dto,
     Func<string, UserBase> createUser)
    {
        var emailExists =
            await _unitOfWork.Users.GetByEmailAsync(dto.Email);

        if (emailExists is not null)
            throw new ConflictException("Email is already registered.");

        var phoneExists =
            await _unitOfWork.Users.GetByPhoneNumberAsync(dto.PhoneNumber);

        if (phoneExists is not null)
            throw new ConflictException("Phone number is already registered.");

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var hashedPassword =
                _passwordHasher.HashPassword(dto.Password);

            UserBase user = createUser(hashedPassword);

            await _unitOfWork.Users.AddAsync(user);

            await _unitOfWork.SaveChangesAsync();

            int userId = user.Id;

            if (dto is RegisterTeacherDto dtoTeacher)
            {
                if (!string.IsNullOrWhiteSpace(dtoTeacher.AffiliateCode))
                {
                    await _affiliateService.GenerateNewUserAffiliate(
                        dtoTeacher.AffiliateCode,
                        userId);
                }
            }

            await _unitOfWork.SaveChangesAsync();

            await _unitOfWork.CommitTransactionAsync();

            return true;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(dto.Login);

        if (user is null)
            user = await _unitOfWork.Users.GetByPhoneNumberAsync(dto.Login);

        if (user is null ||
            !_passwordHasher.CheckPassword(dto.Password, user.HashPassword))
        {
            throw new UnauthorizedException("Invalid login credentials.");
        }

        if (user.IsDeleted)
            throw new UnauthorizedException("This account has been deleted.");

        if (user.IsBlock)
            throw new UnauthorizedException("This account is blocked.");

        if (user is Teacher stoppedTeacher && stoppedTeacher.IsStop)
            throw new UnauthorizedException("This teacher account is stopped.");

        if (user is Teacher teacherAccount)
        {
            await _teacherCodeService.EnsureCodeAsync(teacherAccount);
        }

        // Generate Access Token
        var accessToken = _jwtTokenService.GenerateAccessToken(user);

        // Generate Refresh Token
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        // Hash Refresh Token before saving it
        var hashedRefreshToken =
            _jwtTokenService.HashRefreshToken(refreshToken);

        // Set expiration
        var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(
            user.RememberMe ? 30 : 7);

        // Save hashed refresh token in database
        user.UpdateRefreshToken(
            hashedRefreshToken,
            refreshTokenExpiresAt);

        await _unitOfWork.SaveChangesAsync();

        if (user is Teacher teacher)
        {
            return new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = refreshTokenExpiresAt,
                IsFirstLogin = teacher.IsFirstLogin,
                MustChangePassword = teacher.MustChangePassword
            };
        }
        else
        {
            return new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = refreshTokenExpiresAt
            };
        }
    }

    public async Task<LoginResponseDto> RefreshAsync(string? refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new UnauthorizedException("Refresh token is missing.");

        var hashedRefreshToken =
            _jwtTokenService.HashRefreshToken(refreshToken);

        var user = await _userRepo.GetByRefreshTokenAsync(hashedRefreshToken);

        if (user is null)
            throw new UnauthorizedException("Invalid refresh token.");

        if (user.RefTokenExpiresAt is null ||
            user.RefTokenExpiresAt <= DateTime.UtcNow)
        {
            throw new UnauthorizedException("Refresh token has expired.");
        }

        if (user.IsBlock || user.IsDeleted)
            throw new UnauthorizedException("This account is not available.");

        if (user is Teacher stoppedTeacher && stoppedTeacher.IsStop)
            throw new UnauthorizedException("This teacher account is stopped.");

        var accessToken = _jwtTokenService.GenerateAccessToken(user);

        var newRefreshToken = _jwtTokenService.GenerateRefreshToken();

        var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(
            user.RememberMe ? 30 : 7);

        user.UpdateRefreshToken(
            _jwtTokenService.HashRefreshToken(newRefreshToken),
            refreshTokenExpiresAt);

        await _unitOfWork.SaveChangesAsync();

        return new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken,
            ExpiresAt = refreshTokenExpiresAt,
            IsFirstLogin = user is Teacher teacher ? teacher.IsFirstLogin : null,
            MustChangePassword = user.MustChangePassword
        };
    }

    public async Task LogoutAsync(string? refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return;

        var hashedRefreshToken =
            _jwtTokenService.HashRefreshToken(refreshToken);

        var user = await _userRepo.GetByRefreshTokenAsync(hashedRefreshToken);

        if (user is null)
            return;

        user.UpdateRefreshToken(null, null);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> FirstLogin(FirstLoginDto dto)
    {
        int UserId = _jwtTokenService.GetIdByJwt();

        var user = await _userRepo.GetByIdAsync(UserId);

        if (user is not Teacher teacher)
            return false;

        if (!teacher.IsFirstLogin)
            return false;

        var levels = dto.TeacherLevels
            .Select(x => x.Level)
            .Distinct()
            .ToList();

        if (levels.Count == 0)
            return false;

        var defaultPlan = await _plan.GetPlan(0, true);

        if (defaultPlan == null)
            throw new NotFoundException("Default plan not found.");

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            foreach (var level in levels)
            {
                var teacherLevel = new TeacherLevels(level, UserId);

                await _teacherLevel.AddAsync(teacherLevel);
            }

            teacher.SetFirstLoginFalse();

            var teacherPlan = TeacherPlan.Create(
                UserId,
                defaultPlan.Id,
                defaultPlan.Space,
                defaultPlan.CountOfStudent,
                DefaultPlanDays,
                defaultPlan.Price);

            await _TeacherPlan.AddAsync(teacherPlan);

            await _teacherCodeService.EnsureCodeAsync(teacher);

            await _affiliateService.EnsureAffiliateAsync(
                UserId,
                TeacherAffiliatePercentage);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return true;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }
}
