using FinancialLiteracy.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace FinancialLiteracy.DTOs.Banks
{
    public record BankRequest(
        [Required(ErrorMessage = "Необходимо выбрать банк")]
            BankType? Name
        );
}
