using WiseHomeFinance.Domain.Models;

namespace WiseHomeFinance.Infrastructure.Data.Interfaces
{
    public interface ITransactionRepository : IBaseRepository<Transaction>
    {
        Task RemoveByPersonId(int personId);
        Task<IList<Transaction>> GetAllWithRelations();
    }
}