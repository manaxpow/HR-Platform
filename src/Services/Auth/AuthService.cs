using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IAuthRepository authRepository, IConfiguration configuration, ILogger<AuthService> logger)
    {
        _authRepository = authRepository;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<(LoginResponse Response, string AccessToken, string RefreshToken)> LoginAsync(LoginRequest request)
    {
        var user = await _authRepository.GetByUsernameAsync(request.Username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new ApplicationValidationException(new Dictionary<string, string[]>
            {
                { "Credentials", new[] { "Invalid username or password" } },
            });
        }

        if (!user.IsActive)
        {
            throw new ApplicationValidationException(new Dictionary<string, string[]>
            {
                { "Account", new[] { "Account is inactive" } },
            });
        }

        var accessToken = GenerateJwtToken(user);
        var refreshToken = GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        user.LastLoginAt = DateTime.UtcNow;

        await _authRepository.UpdateAsync(user);

        var response = new LoginResponse
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            RoleId = user.RoleId,
            EmployeeId = user.EmployeeId,
        };

        return (response, accessToken, refreshToken);
    }

    public async Task<bool> LogoutAsync(string userId)
    {
        if (Guid.TryParse(userId, out var id))
        {
            var user = await _authRepository.GetByIdAsync(id);
            if (user != null)
            {
                user.RefreshToken = null;
                user.RefreshTokenExpiryTime = null;
                await _authRepository.UpdateAsync(user);
                return true;
            }
        }

        return false;
    }

    public async Task<(string AccessToken, string RefreshToken)> RefreshTokenAsync(string oldRefreshToken)
    {
        var user = await _authRepository.GetByRefreshTokenAsync(oldRefreshToken);

        if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            throw new ApplicationValidationException(new Dictionary<string, string[]>
            {
                { "Token", new[] { "Invalid or expired refresh token" } },
            });
        }

        var newAccessToken = GenerateJwtToken(user);
        var newRefreshToken = GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _authRepository.UpdateAsync(user);

        return (newAccessToken, newRefreshToken);
    }

    public Task<bool> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        _logger.LogInformation("Forgot password requested for email {Email}", request.Email);
        return Task.FromResult(true);
    }

    public Task<bool> ResetPasswordAsync(ResetPasswordRequest request)
    {
        _logger.LogInformation("Reset password requested");
        return Task.FromResult(true);
    }

    private string GenerateJwtToken(UserAccount user)
    {
        var jwtOptions = _configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
                         ?? throw new InvalidOperationException("JWT configuration is missing.");

        var key = Encoding.UTF8.GetBytes(jwtOptions.SecretKey);
        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.RoleId.ToString()),
            }),
            Expires = DateTime.UtcNow.AddMinutes(jwtOptions.AccessTokenExpirationMinutes),
            Issuer = jwtOptions.Issuer,
            Audience = jwtOptions.Audience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature),
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
}
