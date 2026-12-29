namespace Modrsina.Application.DTOs
{
    public class VideoWatchDto
    {
        public Guid PublicId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string VideoId { get; set; } = string.Empty;
        public int DurationInSeconds { get; set; }
        public int Views { get; set; }
    }

    public class VideoUploadResultDto
    {
        public Guid PublicId { get; set; }
        public string BunnyVideoId { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
