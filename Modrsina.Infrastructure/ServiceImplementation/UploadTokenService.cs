using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Modrsina.Application.Interface;

namespace Modrsina.Infrastructure.ServiceImplementation
{
    public class UploadTokenService : IUploadTokenService
    {
        private const string Purpose = "modrsina-video-upload";

        private readonly byte[] _key;

        public UploadTokenService(IConfiguration configuration)
        {
            var secretKey = configuration["JwtSettings:SecretKey"]
                ?? throw new InvalidOperationException(
                    "JWT SecretKey is missing.");

            _key = Encoding.UTF8.GetBytes($"{Purpose}:{secretKey}");
        }

        public string Create(UploadTicket ticket)
        {
            var payload = string.Join(
                ":",
                ticket.CourseId,
                ticket.TeacherId,
                ticket.ExpiresAt.ToUnixTimeSeconds(),
                ticket.VideoId,
                Encode(ticket.Title));

            return $"{Encode(payload)}.{Sign(payload)}";
        }

        public UploadTicket? Read(string token)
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

            if (fields.Length != 5)
                return null;

            if (!int.TryParse(fields[0], out var courseId))
                return null;

            if (!int.TryParse(fields[1], out var teacherId))
                return null;

            if (!long.TryParse(fields[2], out var expiresAt))
                return null;

            if (string.IsNullOrWhiteSpace(fields[3]))
                return null;

            var title = Decode(fields[4]);

            if (title is null)
                return null;

            var ticket = new UploadTicket
            {
                CourseId = courseId,
                TeacherId = teacherId,
                VideoId = fields[3],
                Title = title,
                ExpiresAt = DateTimeOffset.FromUnixTimeSeconds(expiresAt)
            };

            if (ticket.ExpiresAt <= DateTimeOffset.UtcNow)
                return null;

            return ticket;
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
