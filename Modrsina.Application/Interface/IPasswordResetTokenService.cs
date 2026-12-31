using System.Security.Cryptography;
using System.Text;

namespace Modrsina.Application.Interface
{
    public static class PasswordResetFingerprint
    {
        public static string Of(string hashPassword)
        {
            return Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(hashPassword)))
                .Substring(0, 32);
        }
    }

    public interface IPasswordResetTokenService
    {
        string Create(PasswordResetTicket ticket);

        PasswordResetTicket? Read(string token);
    }

    public class PasswordResetTicket
    {
        public int UserId { get; set; }
        public string PasswordFingerprint { get; set; } = string.Empty;
        public DateTimeOffset ExpiresAt { get; set; }
    }
}
