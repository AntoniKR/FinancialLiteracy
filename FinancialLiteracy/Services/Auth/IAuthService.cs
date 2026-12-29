using FinancialLiteracy.DTOs.Auth;

namespace FinancialLiteracy.Services.Auth
{
    public interface IAuthService
    {
        Task<UserResponse?> RegisterAsync(RegisterRequest request);
        Task<LoginResponse?> LoginAsync(LoginRequest request);
        Task<UserResponse?> GetCurrentUserAsync(Guid userId);
        Task<bool> UserExistsAsync(Guid userId);
    }
}
