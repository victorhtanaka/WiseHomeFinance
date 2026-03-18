using WiseHomeFinance.Domain.Exceptions;
using WiseHomeFinance.Domain.Models;
using WiseHomeFinance.Domain.Enums;
using WiseHomeFinance.Infrastructure.Data.Interfaces;
using WiseHomeFinance.Services.Interfaces;

namespace WiseHomeFinance.Services
{
    // Serviço de domínio de transações.
    // Concentra validações de negócio antes de persistir movimentações financeiras.
    public class TransactionService : BaseService<Transaction>, ITransactionService
    {
        private readonly IPersonRepository _personRepository;
        private readonly ICategoryRepository _categoryRepository;

        public TransactionService(
            ITransactionRepository transactionRepository,
            IPersonRepository personRepository,
            ICategoryRepository categoryRepository) : base(transactionRepository)
        {
            _personRepository = personRepository;
            _categoryRepository = categoryRepository;
        }

        // Retorna transações com dados de pessoa e categoria já carregados.
        public async Task<IList<Transaction>> GetAllWithRelations()
        {
            return await ((ITransactionRepository)Repository).GetAllWithRelations();
        }

        // Cria uma transação aplicando validações de domínio antes da persistência.
        public override async Task<Transaction> Add(Transaction transaction)
        {
            await ValidateTransaction(transaction);
            return await base.Add(transaction);
        }

        // Valida a transação conforme regras do domínio:
        // pessoa deve existir, menor de idade (calculado pela data de nascimento) só lança despesa,
        // categoria deve existir e ser compatível com o tipo da transação.
        private async Task ValidateTransaction(Transaction transaction)
        {
            // Valida a pessoa vinculada
            var person = await _personRepository.GetById(transaction.PersonId);
            if (person == null)
            {
                throw new DomainException("Person not found.");
            }

            // Regra de menor de idade: só pode registrar despesa
            var age = CalculateAge(person.BirthDate);
            if (age < 18 && transaction.Type != TransactionType.Expense)
            {
                throw new DomainException("Minors (under 18) can only register expenses, not income.");
            }

            // Valida a categoria vinculada
            var category = await _categoryRepository.GetById(transaction.CategoryId);
            if (category == null)
            {
                throw new DomainException("Category not found.");
            }

            // Regra de compatibilidade entre tipo da transação e finalidade da categoria
            if (category.Purpose != CategoryContext.Both)
            {
                if (transaction.Type == TransactionType.Expense && category.Purpose != CategoryContext.Expense)
                {
                    throw new DomainException("Cannot register an expense with an income-only category.");
                }
                if (transaction.Type == TransactionType.Income && category.Purpose != CategoryContext.Income)
                {
                    throw new DomainException("Cannot register income with an expense-only category.");
                }
            }
        }

        private static int CalculateAge(DateOnly birthDate)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var age = today.Year - birthDate.Year;

            if (birthDate > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }
    }
}