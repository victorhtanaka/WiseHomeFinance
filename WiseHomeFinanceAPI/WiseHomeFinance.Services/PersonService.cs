using WiseHomeFinance.Domain.Models;
using WiseHomeFinance.Infrastructure.Data.Interfaces;
using WiseHomeFinance.Services.Interfaces;

namespace WiseHomeFinance.Services
{
    // Serviço de domínio de pessoas.
    // Aplica regras específicas antes de delegar operações ao serviço base.
    public class PersonService : BaseService<Person>, IPersonService
    {
        private readonly IPersonRepository _personRepository;
        private readonly ITransactionRepository _transactionRepository;

        public PersonService(IPersonRepository personRepository, ITransactionRepository transactionRepository) 
            : base(personRepository)
        {
            _personRepository = personRepository;
            _transactionRepository = transactionRepository;
        }

        // Remove a pessoa e, antes disso, exclui as transações vinculadas.
        // Mantém consistência referencial conforme regra funcional do projeto.
        public override async Task<Person?> Remove(int id)
        {
            // Primeiro limpa as transações da pessoa para evitar registros órfãos.
            await _transactionRepository.RemoveByPersonId(id);
            return await base.Remove(id);
        }

        // Retorna pessoas com suas transações carregadas.
        public async Task<IList<Person>> GetAllWithTransactions()
        {
            return await _personRepository.GetAllWithTransactions();
        }
    }
}