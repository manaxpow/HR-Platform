using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

public class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _dbContext;

    public AuthRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<UserAccount?> GetByUsernameAsync(string username)
    {
        return _dbContext.UserAccounts
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<UserAccount?> GetByIdAsync(Guid id)
    {
        return await _dbContext.UserAccounts.FindAsync(id);
    }

    public Task<UserAccount?> GetByRefreshTokenAsync(string refreshToken)
    {
        return _dbContext.UserAccounts
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
    }

    public async Task UpdateAsync(UserAccount user)
    {
        _dbContext.UserAccounts.Update(user);
        await _dbContext.SaveChangesAsync();
    }
}
