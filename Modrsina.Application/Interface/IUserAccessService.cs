namespace Modrsina.Application.Interface
{
    public interface IUserAccessService
    {
        Task<bool> CanAccessAsync(int userId);
        Task<bool> IsDeletedAsync(int UserId);
    }
}
