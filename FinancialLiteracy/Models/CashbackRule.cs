using FinancialLiteracy.Models.Enums;

namespace FinancialLiteracy.Models
{
    public class CashbackRule
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid BankId { get; set; }
        public Category Category { get; set; }
        public decimal Percent { get; set; }
        public DateOnly MonthCashback { get; set; }


        public Bank? Bank { get; set; }

    }
}
