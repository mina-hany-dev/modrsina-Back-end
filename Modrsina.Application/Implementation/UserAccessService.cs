using Modrsina.Application.Interface;
using Modrsina.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

            if (user.IsBlock)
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
