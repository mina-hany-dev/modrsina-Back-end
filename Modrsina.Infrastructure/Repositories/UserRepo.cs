using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Infrastructure.Repositories
{
    public class UserRepo : IUserRepo
    {
        private readonly ModrsinadbContext _context;

        public UserRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task<UserBase?> GetByIdAsync(int id)
        {
            return await _context.users
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<UserBase?> GetByEmailAsync(string email)
        {
            return await _context.users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<UserBase?> GetByPhoneNumberAsync(string phoneNumber)
        {
            return await _context.users
                .FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);
        }

        public async Task<UserBase?> GetByRefreshTokenAsync(string hashedRefreshToken)
        {
            return await _context.users
                .FirstOrDefaultAsync(u => u.RefToken == hashedRefreshToken);
        }

        public async Task<int> AddAsync(UserBase user)
        {
            await _context.users.AddAsync(user);
            return user.Id;

        }

        public void Update(UserBase user)
        {
            _context.users.Update(user);
        }
        public async Task<int?> GetIdByPublicId(Guid publicId)
        {
            return await _context.users
                .Where(u => u.PublicId == publicId)
                .Select(u => (int?)u.Id)
                .FirstOrDefaultAsync();
        }
    }
}
