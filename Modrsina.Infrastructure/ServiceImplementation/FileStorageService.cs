using Microsoft.AspNetCore.Hosting;
using Modrsina.Application.Interface;
using Modrsina.Application.Exceptions;

namespace Modrsina.Infrastructure.ServiceImplementation
{
    public class FileStorageService : IFileStorageService
    {
        private static readonly string[] AllowedExtensions =
        {
            ".jpg", ".jpeg", ".png", ".webp", ".pdf"
        };

        private readonly IWebHostEnvironment _environment;

        public FileStorageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> SaveAsync(
            IImageFile file,
            string folder,
            CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0)
                throw new BadRequestException("File is required.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
                throw new BadRequestException(
                    "Only jpg, jpeg, png, webp and pdf files are allowed.");

            var root = string.IsNullOrWhiteSpace(_environment.WebRootPath)
                ? Path.Combine(_environment.ContentRootPath, "wwwroot")
                : _environment.WebRootPath;

            var directory = Path.Combine(root, folder);

            Directory.CreateDirectory(directory);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var path = Path.Combine(directory, fileName);

            await using var target = File.Create(path);
            await using var source = file.OpenReadStream();

            await source.CopyToAsync(target, cancellationToken);

            return $"/{folder}/{fileName}";
        }
    }
}
