using System.ComponentModel.DataAnnotations;

namespace FinancialLiteracy.DTOs.Auth
{
    public record LoginRequest(
        [Required(ErrorMessage ="Необходимо ввести email")]
        [EmailAddress(ErrorMessage = "Необходимо ввести email")] 
            string Email,
        [Required(ErrorMessage = "Необходимо ввести пароль")]
            string Password
        );
}
