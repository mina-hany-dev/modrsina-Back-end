using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using System.Security.Cryptography;

public class TeacherCodeService : ITeacherCodeService
{
    private readonly ITeacherCode _teacherCodeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TeacherCodeService(
        ITeacherCode teacherCodeRepository,
        IUnitOfWork unitOfWork)
    {
        _teacherCodeRepository = teacherCodeRepository;
        _unitOfWork = unitOfWork;
    }

    public string CreateCodeForTeacher(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Teacher name cannot be empty.");

        string normalizedName = NormalizeName(name);

        string randomPart = GenerateRandomCode(4);

        return $"{normalizedName}-{randomPart}";
    }

    public async Task<string> AddCodeAsync(Teacher teacher)
    {
        if (teacher == null)
            throw new ArgumentNullException(nameof(teacher));

        string code = await CreateUniqueCodeAsync(teacher);

        TeacherCode teacherCode = new TeacherCode(code, teacher.Id);

        await _teacherCodeRepository.AddCodeAsync(teacherCode);
        await _unitOfWork.SaveChangesAsync();

        return code;
    }

    public async Task<string> EnsureCodeAsync(Teacher teacher)
    {
        if (teacher == null)
            throw new ArgumentNullException(nameof(teacher));

        var existing = await _teacherCodeRepository.GetByTeacherIdAsync(teacher.Id);

        if (existing is not null)
            return existing.Code;

        return await AddCodeAsync(teacher);
    }

    public async Task<string> CreateUniqueCodeAsync(Teacher teacher)
    {
        if (teacher == null)
            throw new ArgumentNullException(nameof(teacher));

        string code;

        do
        {
            code = CreateCodeForTeacher(
                $"{teacher.FirstName} {teacher.LastName}");
        }
        while (await _teacherCodeRepository.IsCodeExistsAsync(code));

        return code;
    }

    private static string NormalizeName(string name)
    {
        const string fallback = "TEACHER";

        if (string.IsNullOrWhiteSpace(name))
            return fallback;

        name = name.Trim();

        bool isEnglish = name.All(c =>
            (c >= 'A' && c <= 'Z') ||
            (c >= 'a' && c <= 'z') ||
            c == ' ');

        if (!isEnglish)
            return fallback;

        string normalized = name.ToUpperInvariant();

        normalized = string.Join("-",
            normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        return normalized.Length > 10
            ? normalized[..10]
            : normalized;
    }

    public static string GenerateRandomCode(int length)
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        return new string(
            Enumerable.Range(0, length)
                .Select(_ => chars[RandomNumberGenerator.GetInt32(chars.Length)])
                .ToArray());
    }
}
