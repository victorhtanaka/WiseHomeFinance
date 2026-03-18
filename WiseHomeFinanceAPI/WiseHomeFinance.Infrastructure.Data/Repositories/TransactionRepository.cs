using WiseHomeFinance.Infrastructure.Data.Context;
using WiseHomeFinance.Infrastructure.Data.Interfaces;
using WiseHomeFinance.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace WiseHomeFinance.Infrastructure.Data.Repositories
{
    public class TransactionRepository : BaseRepository<Transaction>, ITransactionRepository
    {
        private readonly WiseHomeFinanceContext _context;

        public TransactionRepository(WiseHomeFinanceContext context) : base(context)
        {
            _context = context;
        }

        public async Task RemoveByPersonId(int personId)
        {
            var transactions = await _context.Transactions
                .Where(t => t.PersonId == personId)
                .ToListAsync();
            
            if (transactions.Any())
            {
                _context.Transactions.RemoveRange(transactions);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IList<Transaction>> GetAllWithRelations()
        {
            return await _context.Transactions
                .Include(t => t.Person)
                .Include(t => t.Category)
                .ToListAsync();
        }
    }
}