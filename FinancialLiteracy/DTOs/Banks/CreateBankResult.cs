using FinancialLiteracy.Models.Enums;

namespace FinancialLiteracy.DTOs.Banks
{
    public record CreateBankResult(
        CreateBankStatus Status,
        BankResponse? Bank
        );
}
