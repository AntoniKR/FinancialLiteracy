using FinancialLiteracy.DTOs.Auth;

namespace FinancialLiteracy.Services.JWT
{
    public interface IJwtService
    {
        LoginResponse GenerateToken(Guid userId);
    }
}
