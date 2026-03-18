using AutoMapper;
using WiseHomeFinance.Application.Dtos;
using WiseHomeFinance.Application.Interfaces;
using WiseHomeFinance.Domain.Models;
using WiseHomeFinance.Services.Interfaces;

namespace WiseHomeFinance.Application
{
    // Serviço de aplicação de transações.
    // Sobrescreve a listagem para retornar dados com relacionamentos carregados.
    public class TransactionApplicationService : BaseApplicationService<Transaction, TransactionDTO>, ITransactionApplicationService
    {
        public TransactionApplicationService(IMapper mapper, ITransactionService transactionService) 
            : base(mapper, transactionService)
        {
        }

        // Retorna as transações já com pessoa e categoria associadas,
        // facilitando a exibição direta no frontend.
        public override async Task<IList<TransactionDTO>> GetAll()
        {
            var transactions = await ((ITransactionService)Service).GetAllWithRelations();
            return Mapper.Map<IList<TransactionDTO>>(transactions);
        }
    }
}