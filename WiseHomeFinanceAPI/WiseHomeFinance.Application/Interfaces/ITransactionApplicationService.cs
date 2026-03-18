using WiseHomeFinance.Application.Dtos;

namespace WiseHomeFinance.Application.Interfaces
{
    // Interface de aplicação para operações de transação.
    // Atualmente utiliza o contrato CRUD herdado da interface base.
    public interface ITransactionApplicationService : IBaseApplicationService<TransactionDTO>
    {
    }
}