using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;

namespace Modrsina.Infrastructure.ServiceImplementation
{
    public class UserAccessService : IUserAccessService
    {
        private readonly IUserRepo _userRepo;

        public UserAccessService(IUserRepo userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<bool> CanAccessAsync(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId);

            if (user == null)
                return false;

            if (user.IsBlock || user.IsDeleted)
                return false;

            if (user is Teacher teacher && teacher.IsStop)
                return false;

            return true;
        }
        public async Task<bool> IsDeletedAsync(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId);

            return user?.IsDeleted ?? false;
        }
    }
}
