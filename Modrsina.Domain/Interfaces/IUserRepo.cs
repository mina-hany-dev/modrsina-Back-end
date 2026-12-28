using Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Domain.Interfaces
{
    public interface IUserRepo
    {
        Task<int?> GetIdByPublicId(Guid publicId);
        Task<UserBase?> GetByIdAsync(int id);
        Task<UserBase?> GetByEmailAsync(string email);
        Task<UserBase?> GetByPhoneNumberAsync(string phoneNumber);
        Task<UserBase?> GetByRefreshTokenAsync(string hashedRefreshToken);

        Task<int> AddAsync(UserBase user);
        void Update(UserBase user);
    }
}
