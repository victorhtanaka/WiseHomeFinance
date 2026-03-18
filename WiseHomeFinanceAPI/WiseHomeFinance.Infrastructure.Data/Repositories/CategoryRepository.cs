using WiseHomeFinance.Infrastructure.Data.Context;
using WiseHomeFinance.Infrastructure.Data.Interfaces;
using WiseHomeFinance.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace WiseHomeFinance.Infrastructure.Data.Repositories
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        private readonly WiseHomeFinanceContext _context;

        public CategoryRepository(WiseHomeFinanceContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IList<Category>> GetAllWithTransactions()
        {
            return await _context.Categories
                .Include(c => c.Transactions)
                .ToListAsync();
        }
    }
}