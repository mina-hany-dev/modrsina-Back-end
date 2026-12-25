namespace Modrsina.Application.Interface
{
    public interface IUserAccessService
    {
        Task<bool> CanAccessAsync(int userId);
    }
}
