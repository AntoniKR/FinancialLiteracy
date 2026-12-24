using FinancialLiteracy.Models.Enums;

namespace FinancialLiteracy.Models
{
    public class IncomeCategory
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public required string Name { get; set; }
        public DateTime? ArchivedAt { get; set; }


        public User? User { get; set; }

    }
}
