namespace Modrsina.Application.DTOs
{
    public class PasswordResetTokenDto
    {
        public string Token { get; set; } = string.Empty;
        public long ExpireAt { get; set; }
    }

    public class TemporaryPasswordDto
    {
        public string TemporaryPassword { get; set; } = string.Empty;
        public bool MustChangePassword { get; set; }
    }

    public class ConfirmPasswordResetDto
    {
        public string Token { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}
