using WiseHomeFinance.Domain.Models;

namespace WiseHomeFinance.Services.Interfaces
{
    public interface ITransactionService : IBaseService<Transaction>
    {
        // Retorna transações com os relacionamentos necessários para exibição (pessoa e categoria).
        Task<IList<Transaction>> GetAllWithRelations();
    }
}