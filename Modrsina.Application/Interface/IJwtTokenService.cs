using Modrsina.Domain.Entities;

namespace Modrsina.Application.Interface;

public interface IJwtTokenService
{
    string GenerateAccessToken(UserBase user);
    int GetIdByJwt();
    string GenerateRefreshToken();
    string HashRefreshToken(string refreshToken);
}