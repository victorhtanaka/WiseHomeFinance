using WiseHomeFinance.Domain.Models;

namespace WiseHomeFinance.Infrastructure.Data.Interfaces
{
    public interface IPersonRepository : IBaseRepository<Person>
    {
        Task<IList<Person>> GetAllWithTransactions();
    }
}