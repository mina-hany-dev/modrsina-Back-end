namespace Modrsina.Application.DTOs
{
    public class PasswordResetTokenDto
    {
        public string Token { get; set; } = string.Empty;
        public long ExpireAt { get; set; }
    }

    public class ConfirmPasswordResetDto
    {
        public string Token { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}
