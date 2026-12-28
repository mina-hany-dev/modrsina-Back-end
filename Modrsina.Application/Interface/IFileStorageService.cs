namespace Modrsina.Application.Interface
{
    public interface IFileStorageService
    {
        Task<string> SaveAsync(
            IImageFile file,
            string folder,
            CancellationToken cancellationToken = default);
    }
}
