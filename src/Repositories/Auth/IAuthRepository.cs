using System;
using System.Threading.Tasks;

public interface IAuthRepository
{
    Task<UserAccount?> GetByUsernameAsync(string username);

    Task<UserAccount?> GetByIdAsync(Guid id);

    Task<UserAccount?> GetByRefreshTokenAsync(string refreshToken);

    Task UpdateAsync(UserAccount user);
}
