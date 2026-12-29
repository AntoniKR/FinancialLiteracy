using FinancialLiteracy.Data;
using FinancialLiteracy.DTOs.Banks;
using FinancialLiteracy.Models;
using FinancialLiteracy.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FinancialLiteracy.Services.Banks
{
    public class BankService : IBankService
    {
        private readonly FinancialDbContext _db;

        public BankService(FinancialDbContext db)
        {
            _db = db;
        }
        public async Task<BankResponse?> GetBankByIdAsync(Guid userId, Guid id)
        {
            // Берем банк, который не удален (не архивирован)
            return await _db.Banks
                .Where(b => b.UserId == userId
                    && b.Id == id
                    && b.ArchivedAt == null)
                .Select(b => new BankResponse
                (
                    b.Id,
                    b.Name
                ))
                .FirstOrDefaultAsync();
        }

        public async Task<IReadOnlyList<BankResponse>> GetBanksAsync(Guid userId)
        {
            IReadOnlyList<BankResponse> banks = await _db.Banks
                .Where(b => b.UserId == userId && b.ArchivedAt == null)
                .Select(b => new BankResponse
                (
                    b.Id,
                    b.Name
                ))
                .ToListAsync();
            return banks;
        }
        public async Task<CreateBankResult> CreateBankAsync(Guid userId, BankRequest request)
        {
            var existBank = await _db.Banks
                .Where(b => b.UserId == userId && b.Name == request.Name)
                .FirstOrDefaultAsync();

            if (existBank is not null)
            {
                if(existBank.ArchivedAt is null)
                    return new CreateBankResult(CreateBankStatus.AlreadyExists, ToResponse(existBank));  // Если банк активен и есть у юзера
                else
                {
                    existBank.ArchivedAt = null;
                    await _db.SaveChangesAsync();
                    return new CreateBankResult(CreateBankStatus.Restored, ToResponse(existBank));  // Если банк был удален
                }
            }                
            else
            {               
                Bank bank = new Bank
                {
                    UserId = userId,
                    Name = request.Name.Value
                };

                _db.Banks.Add(bank);
                try
                {
                    await _db.SaveChangesAsync();
                }
                catch(DbUpdateException ex)
                    when(ex.InnerException is PostgresException pgEx
                        && pgEx.SqlState == PostgresErrorCodes.UniqueViolation
                        && pgEx.ConstraintName == "IX_Banks_UserId_Name")
                {
                    _db.Entry(bank).State = EntityState.Detached;
                    return new CreateBankResult(CreateBankStatus.AlreadyExists, null);  // При двух одновременных запросах пишем, что уже есть банк
                }
                
                return new CreateBankResult(CreateBankStatus.Created, ToResponse(bank));  // Если такого банка не было
            }
        }


        public async Task<bool> ArchiveBankAsync(Guid userId, Guid id)
        {
            // Без загрузки сущности и change tracker. За 1 SQL запрос 
            var affectedRows = await _db.Banks
                .Where(b => b.UserId == userId 
                        && b.Id == id 
                        && b.ArchivedAt == null)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(b => b.ArchivedAt, DateTime.UtcNow));
            if (affectedRows == 1)
                return true;

            return await _db.Banks
                .AnyAsync(b => b.UserId == userId && b.Id == id);              
        }


        private static BankResponse ToResponse(Bank bank) => new
            (bank.Id,
            bank.Name);
    }
}
