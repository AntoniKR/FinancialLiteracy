using FinancialLiteracy.Models.Enums;

namespace FinancialLiteracy.Models
{
    public class Transaction
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public Guid BankId { get; set; }
        public Category Category { get; set; }
        public decimal Sum { get; set; }
        public DateOnly DateTransaction { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        public decimal SumCashback { get; set; }
        public decimal PercentCashback { get; set; }

        public Bank? Bank { get; set; }
        public User? User { get; set; }
    }
}
