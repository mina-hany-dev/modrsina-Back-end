using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;

namespace Modrsina.Infrastructure.Data
{
    public static class AdminSeeder
    {
        public static async Task SeedAsync(
            ModrsinadbContext context,
            IPasswordHasher passwordHasher,
            IConfiguration configuration,
            ILogger logger)
        {
            var email = configuration["AdminSeed:Email"];
            var password = configuration["AdminSeed:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            var hasAdmin = await context.users
                .AnyAsync(x => x.Role == Roles.Admin);

            if (hasAdmin)
                return;

            var admin = UserBase.CreateAdmin(
                configuration["AdminSeed:FirstName"] ?? "Admin",
                configuration["AdminSeed:LastName"] ?? "User",
                configuration["AdminSeed:PhoneNumber"] ?? string.Empty,
                email,
                configuration["AdminSeed:Country"] ?? "EG",
                passwordHasher.HashPassword(password));

            await context.users.AddAsync(admin);
            await context.SaveChangesAsync();

            logger.LogInformation(
                "Seeded the first admin account for {Email}.",
                email);
        }
    }
}
