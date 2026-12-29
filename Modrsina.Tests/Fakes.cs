using Modrsina.Application.Interface;

namespace Modrsina.Tests
{
    public sealed class FakeImageFile : IImageFile
    {
        private readonly byte[] _bytes;

        public FakeImageFile(
            string fileName,
            string contentType,
            byte[]? bytes = null)
        {
            FileName = fileName;
            ContentType = contentType;
            _bytes = bytes ?? new byte[] { 1, 2, 3 };
        }

        public string FileName { get; }
        public string ContentType { get; }
        public long Length => _bytes.Length;

        public Stream OpenReadStream()
        {
            return new MemoryStream(_bytes);
        }
    }

    public sealed class FakeFileStorageService : IFileStorageService
    {
        public string? LastFolder { get; private set; }
        public string? LastFileName { get; private set; }

        public Task<string> SaveAsync(
            IImageFile file,
            string folder,
            CancellationToken cancellationToken = default)
        {
            LastFolder = folder;
            LastFileName = file.FileName;

            return Task.FromResult($"/{folder}/stored.png");
        }
    }

    public sealed class FakeBunnyStreamService : IBunnyStreamService
    {
        private readonly bool _fail;
        private readonly int _duration;
        private readonly int _status;

        public FakeBunnyStreamService(
            bool fail = false,
            int duration = 0,
            int status = 1)
        {
            _fail = fail;
            _duration = duration;
            _status = status;
        }

        public Task<string> CreateVideoAsync(
            string title,
            CancellationToken cancellationToken = default)
        {
            if (_fail)
                throw new HttpRequestException("Bunny is down.");

            return Task.FromResult("bunny-video-id");
        }

        public BunnyUploadCredentials CreateUploadCredentials(
            string videoId,
            DateTimeOffset expireAt)
        {
            return new BunnyUploadCredentials
            {
                LibraryId = "library-id",
                TusEndpoint = "https://video.bunnycdn.com/tusupload",
                Signature = "signature",
                ExpireAt = expireAt
            };
        }

        public Task<string> UploadVideoAsync(
            string title,
            Stream videoStream,
            CancellationToken cancellationToken = default)
        {
            if (_fail)
                throw new HttpRequestException("Bunny is down.");

            return Task.FromResult("bunny-video-id");
        }

        public Task<int> GetVideoStatusAsync(
            string videoId,
            CancellationToken cancellationToken = default)
        {
            if (_fail)
                throw new HttpRequestException("Bunny is down.");

            return Task.FromResult(_status);
        }

        public Task<int> GetVideoDurationAsync(
            string videoId,
            CancellationToken cancellationToken = default)
        {
            if (_fail)
                throw new HttpRequestException("Bunny is down.");

            return Task.FromResult(_duration);
        }
    }
}
