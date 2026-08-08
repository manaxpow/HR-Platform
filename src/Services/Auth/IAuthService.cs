using System;
using System.Threading.Tasks;

public interface IAuthService
{
    Task<(LoginResponse Response, string AccessToken, string RefreshToken)> LoginAsync(LoginRequest request);

    Task<bool> LogoutAsync(string userId);

    Task<(string AccessToken, string RefreshToken)> RefreshTokenAsync(string oldRefreshToken);

    Task<bool> ForgotPasswordAsync(ForgotPasswordRequest request);

    Task<bool> ResetPasswordAsync(ResetPasswordRequest request);
}
