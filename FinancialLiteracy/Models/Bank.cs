using FinancialLiteracy.Models.Enums;

namespace FinancialLiteracy.Models
{
    public class Bank
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public required string Name { get; set; }
        public ICollection<CashbackRule> CashbackRules { get; set; } = new List<CashbackRule>();
        public DateTime? ArchivedAt { get; set; }

        public User? User { get; set; }

    }
}
