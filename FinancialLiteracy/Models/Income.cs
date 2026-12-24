using FinancialLiteracy.Models.Enums;

namespace FinancialLiteracy.Models
{
    public class Income
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public Guid IncomeCategoryId { get; set; }
        public decimal Sum { get; set; }
        public DateOnly DateIncome { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        public IncomeCategory? IncomeCategory { get; set; }
        public User? User { get; set; }

    }
}
