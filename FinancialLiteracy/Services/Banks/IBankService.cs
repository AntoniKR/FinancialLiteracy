using FinancialLiteracy.DTOs.Banks;

namespace FinancialLiteracy.Services.Banks
{
    public interface IBankService
    {
        Task<IReadOnlyList<BankResponse>> GetBanksAsync(Guid userId);
        Task<BankResponse?> GetBankByIdAsync(Guid userId, Guid id);
        Task<CreateBankResult> CreateBankAsync(Guid userId, BankRequest request);
        Task<bool> ArchiveBankAsync(Guid userId, Guid id);
    }
}
