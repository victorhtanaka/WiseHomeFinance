using WiseHomeFinance.Infrastructure.Data.Context;
using WiseHomeFinance.Infrastructure.Data.Interfaces;
using WiseHomeFinance.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace WiseHomeFinance.Infrastructure.Data.Repositories
{
    public class PersonRepository : BaseRepository<Person>, IPersonRepository
    {
        private readonly WiseHomeFinanceContext _context;

        public PersonRepository(WiseHomeFinanceContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IList<Person>> GetAllWithTransactions()
        {
            return await _context.People
                .Include(p => p.Transactions)
                .ToListAsync();
        }
    }
}