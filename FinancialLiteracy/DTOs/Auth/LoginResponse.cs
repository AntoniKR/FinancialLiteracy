using System.ComponentModel.DataAnnotations;

namespace FinancialLiteracy.DTOs.Auth
{
    public record LoginResponse(
        string Token,
        DateTimeOffset ExpiresAt
        );
}
