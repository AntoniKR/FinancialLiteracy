using FinancialLiteracy.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace FinancialLiteracy.DTOs.Banks
{
    public record BankResponse(
            Guid Id,
            BankType Name
        );
}
