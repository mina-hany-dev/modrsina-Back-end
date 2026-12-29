namespace Modrsina.Application.Interface;

public interface IUploadTokenService
{
    string Create(UploadTicket ticket);

    UploadTicket? Read(string token);
}

public class UploadTicket
{
    public int CourseId { get; set; }
    public int TeacherId { get; set; }
    public string VideoId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
}
