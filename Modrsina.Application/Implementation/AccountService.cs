using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Domain.enums;
using System.Runtime.CompilerServices;

public class AccountService : IAccountService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUserRepo _userRepo;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ITeacherLevel _teacherLevel;
    private readonly ITeacherPlan _TeacherPlan;
    private readonly IPlan _plan;
    private readonly ITeacherCodeService _teacherCodeService;
    private readonly IAffiliateService _affiliateService;


    public AccountService(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IUserRepo userrepo,
        ITeacherLevel teacherLevel,
        ITeacherPlan teacherPlan,
        IPlan plan,
        ITeacherCodeService teacherCodeService,
        IAffiliateService affiliateService)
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
    }

    public Task<bool> RegisterStudentAsync(RegisterStudentDto dto)
    {
        return RegisterAsync(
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

        if (user.IsBlock)
            throw new UnauthorizedException("This account is blocked.");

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
                IsFirstLogin = teacher.IsFirstLogin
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

        if (!levels.Any())
            return false;

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            // Upload Image
            // var imagePath = await _imageService.UploadAsync(dto.Img);
            // if (string.IsNullOrEmpty(imagePath))
            //     throw new Exception("Image upload failed");
            // teacher.SetImage(imagePath);

            // Add Teacher Levels
            foreach (var level in levels)
            {
                var teacherLevel = new TeacherLevels(level, UserId);

                await _teacherLevel.AddAsync(teacherLevel);
            }
            teacher.SetFirstLoginFalse();
            var defaultPlan = await _plan.GetPlan(0, true);
            if(defaultPlan == null)
            {
                return false;
            }

            var teacherPlan = TeacherPlan.Create(UserId,defaultPlan.Id,defaultPlan.Space,defaultPlan.CountOfStudent,7,defaultPlan.Price); // Desgin Of End The Date
            await _TeacherPlan.AddAsync(teacherPlan);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return true;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
        finally
        {
            await _unitOfWork.DisposeAsync();
        }
    }
    //public async Task AcceptTeacher(int id)
    //{
    //    var user = await _userRepo.GetByIdAsync(id);

    //    if (user == null)
    //        throw new NotFoundException("Teacher not found.");

    //    if (user is not Teacher teacher)
    //        throw new BadRequestException("User is not a teacher.");

    //    var plan = await _plan.GetPlan(0, true);

    //    if (plan == null)
    //        throw new NotFoundException("Default plan not found.");

    //    await _unitOfWork.BeginTransactionAsync();

    //    try
    //    {
    //        teacher.UpdateState(State.Approved);

    //        var teacherPlan = TeacherPlan.Create(
    //            id,
    //            plan.Id,
    //            plan.Space,
    //            plan.CountOfStudent,
    //            7
    //        );

    //        await _teacherCodeService.AddCodeAsync(teacher);
    //        await _affiliateService.CreateAsync(teacher.PublicId,10);
    //        await _TeacherPlan.AddAsync(teacherPlan);

    //        await _unitOfWork.SaveChangesAsync();

    //        await _unitOfWork.CommitTransactionAsync();
    //    }
    //    catch
    //    {
    //        await _unitOfWork.RollbackTransactionAsync();
    //        throw;
    //    }
    //}

}