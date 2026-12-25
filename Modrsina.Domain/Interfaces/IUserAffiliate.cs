using Modrsina.Domain.Entities;

namespace Modrsina.Domain.Interfaces
{
    public interface IUserAffiliate
    {
        // Add referral record
        Task AddAsync(UserAffiliate userAffiliate);

        // Get referral by the newly registered teacher
        Task<UserAffiliate?> GetByNewTeacherIdAsync(int teacherId);

        // Get all referrals made by a specific user
        Task<List<UserAffiliate>> GetByOldUserIdAsync(int userId);

        // Check whether a teacher already has a referral
        Task<bool> ExistsByNewTeacherIdAsync(int teacherId);
    }
}