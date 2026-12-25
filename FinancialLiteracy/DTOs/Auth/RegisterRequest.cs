using System.ComponentModel.DataAnnotations;

namespace FinancialLiteracy.DTOs.Auth
{
    public record RegisterRequest(
        [Required(ErrorMessage ="Необходимо ввести email")]
        [EmailAddress(ErrorMessage = "Необходимо ввести email")] 
            string Email,
        [Required(ErrorMessage = "Необходимо ввести пароль")]
        [StringLength(128, MinimumLength = 8, ErrorMessage = "Пароль должен быть от 8 до 128 символов")]
            string Password,
        [Required(ErrorMessage = "Имя пользователя не может быть пустым!")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Необходимо ввести имя пользователя")]
            string Name
        );
}
