using Microsoft.EntityFrameworkCore;
using WiseHomeFinance.Domain.Models;

namespace WiseHomeFinance.Infrastructure.Data.Context
{
    public class WiseHomeFinanceContext(DbContextOptions<WiseHomeFinanceContext> options) : DbContext(options)
    {
        public DbSet<Person>      People       { get; set; }
        public DbSet<Category>    Categories   { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        
        // Seta automaticamente os campos de auditoria (CreatedAt/UpdatedAt)
        // convertidos para o fuso horário de Brasília antes de persistir.
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries()
                .Where(e => e.Entity.GetType().GetProperty("CreatedAt") != null))
            {
                if (entry.State == EntityState.Added)
                    entry.Property("CreatedAt").CurrentValue = Util.HrBrasilia(DateTime.UtcNow);

                if (entry.State == EntityState.Modified)
                    entry.Property("UpdatedAt").CurrentValue = Util.HrBrasilia(DateTime.UtcNow);
            }

            return await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    
    // Utilitário de conversão de fuso horário para o horário de Brasília.
    public class Util
    {
        public static DateTime HrBrasilia(DateTime prmDate)
        {
            TimeZoneInfo hrBrasilia = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
            return TimeZoneInfo.ConvertTimeFromUtc(prmDate, hrBrasilia);
        }
    }
}
