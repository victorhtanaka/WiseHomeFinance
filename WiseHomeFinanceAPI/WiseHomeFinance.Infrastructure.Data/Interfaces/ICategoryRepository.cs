using WiseHomeFinance.Domain.Models;

namespace WiseHomeFinance.Infrastructure.Data.Interfaces
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        Task<IList<Category>> GetAllWithTransactions();
    }
}