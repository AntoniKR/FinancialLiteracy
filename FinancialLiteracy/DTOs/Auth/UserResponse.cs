using System.ComponentModel.DataAnnotations;

namespace FinancialLiteracy.DTOs.Auth
{
    public record UserResponse(
        Guid Id,
        string Email,
        string Name
        );
}
