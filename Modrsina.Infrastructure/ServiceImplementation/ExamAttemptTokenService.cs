using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Modrsina.Application.Interface;

namespace Modrsina.Infrastructure.ServiceImplementation
{
    public class ExamAttemptTokenService : IExamAttemptTokenService
    {
        private const string Purpose = "modrsina-exam-attempt";

        private readonly byte[] _key;

        public ExamAttemptTokenService(IConfiguration configuration)
        {
            var secretKey = configuration["JwtSettings:SecretKey"]
                ?? throw new InvalidOperationException(
                    "JWT SecretKey is missing.");

            _key = Encoding.UTF8.GetBytes($"{Purpose}:{secretKey}");
        }

        public string Create(ExamAttemptTicket ticket)
        {
            var payload = string.Join(
                ":",
                ticket.ExamId,
                ticket.StudentId,
                ticket.ExpiresAt?.ToUnixTimeSeconds() ?? 0);

            return $"{Encode(payload)}.{Sign(payload)}";
        }

        public ExamAttemptTicket? Read(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            var parts = token.Split('.');

            if (parts.Length != 2)
                return null;

            var payload = Decode(parts[0]);

            if (payload is null)
                return null;

            if (!CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(Sign(payload)),
                    Encoding.UTF8.GetBytes(parts[1].ToUpperInvariant())))
                return null;

            var fields = payload.Split(':');

            if (fields.Length != 3)
                return null;

            if (!int.TryParse(fields[0], out var examId))
                return null;

            if (!int.TryParse(fields[1], out var studentId))
                return null;

            if (!long.TryParse(fields[2], out var expiresAt))
                return null;

            return new ExamAttemptTicket
            {
                ExamId = examId,
                StudentId = studentId,
                ExpiresAt = expiresAt == 0
                    ? null
                    : DateTimeOffset.FromUnixTimeSeconds(expiresAt)
            };
        }

        private string Sign(string payload)
        {
            using var hmac = new HMACSHA256(_key);

            return Convert.ToHexString(
                hmac.ComputeHash(Encoding.UTF8.GetBytes(payload)));
        }

        private static string Encode(string value)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(value))
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }

        private static string? Decode(string value)
        {
            var normalized = value
                .Replace('-', '+')
                .Replace('_', '/');

            switch (normalized.Length % 4)
            {
                case 2:
                    normalized += "==";
                    break;
                case 3:
                    normalized += "=";
                    break;
                case 1:
                    return null;
            }

            try
            {
                return Encoding.UTF8.GetString(
                    Convert.FromBase64String(normalized));
            }
            catch (FormatException)
            {
                return null;
            }
        }
    }
}
