using Microsoft.EntityFrameworkCore;
using FinancialLiteracy.Models;

namespace FinancialLiteracy.Data
{
    public class FinancialDbContext : DbContext
    {
        public FinancialDbContext(DbContextOptions<FinancialDbContext> options) : base(options) { }

        public DbSet<Bank> Banks { get; set; }
        public DbSet<CashbackRule> CashbackRules { get; set; }
        public DbSet<Income> Incomes { get; set; }
        public DbSet<IncomeCategory> IncomeCategories { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach(var diffKey in modelBuilder.Model
                .GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys())
                .Where(fk => fk.PrincipalEntityType.ClrType == typeof(User)))
            {
                diffKey.DeleteBehavior = DeleteBehavior.Cascade;
            }



            modelBuilder.Entity<Bank>()
                .Property(n => n.Name)
                .HasMaxLength(30);
            modelBuilder.Entity<IncomeCategory>()
                .Property(n => n.Name)
                .HasMaxLength(20);

            modelBuilder.Entity<CashbackRule>()
                .Property(p => p.Percent)
                .HasPrecision(5, 2);
            modelBuilder.Entity<Income>()
                .Property(i => i.Sum)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Sum)
                .HasPrecision(12, 2);
            modelBuilder.Entity<Transaction>()
                .Property(t => t.SumCashback)
                .HasPrecision(10, 2);
            modelBuilder.Entity<Transaction>()
                .Property(t => t.PercentCashback)
                .HasPrecision(5, 2);


            modelBuilder.Entity<User>()
                .HasIndex(e => e.Email)
                .IsUnique();

            modelBuilder.Entity<CashbackRule>()
                .HasIndex(x => new
                {
                    x.BankId,
                    x.Category,
                    x.MonthCashback
                })
                .IsUnique();

            modelBuilder.Entity<Bank>()
                .Property(b => b.Name)
                .HasConversion<string>();
            modelBuilder.Entity<CashbackRule>()
                .Property(c => c.Category)
                .HasConversion<string>();
            modelBuilder.Entity<Transaction>()
                .Property(t => t.Category)
                .HasConversion<string>();

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Bank)
                .WithMany()
                .HasForeignKey(t => t.BankId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Income>()
                .HasOne(i => i.IncomeCategory)
                .WithMany()
                .HasForeignKey(i => i.IncomeCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bank>()
                .HasIndex(b => new { b.UserId, b.Name })
                .IsUnique();

        }

    }
}
