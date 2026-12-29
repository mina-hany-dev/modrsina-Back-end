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

    public class CreateVideoUploadDto
    {
        public int CourseId { get; set; }
        public string FileName { get; set; } = string.Empty;
    }

    public class VideoUploadSessionDto
    {
        public string UploadToken { get; set; } = string.Empty;
        public string TusEndpoint { get; set; } = string.Empty;
        public string VideoId { get; set; } = string.Empty;
        public string LibraryId { get; set; } = string.Empty;
        public string Signature { get; set; } = string.Empty;
        public long ExpireAt { get; set; }
        public string Title { get; set; } = string.Empty;
    }

    public class CompleteVideoUploadDto
    {
        public string UploadToken { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
