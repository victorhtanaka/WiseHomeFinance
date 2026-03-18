using AutoMapper;
using WiseHomeFinance.Application.Dtos;
using WiseHomeFinance.Application.Interfaces;
using WiseHomeFinance.Domain.Enums;
using WiseHomeFinance.Domain.Models;
using WiseHomeFinance.Services.Interfaces;

namespace WiseHomeFinance.Application
{
    // Serviço de aplicação de pessoas.
    // Além do CRUD, calcula totais individuais e consolidados para o dashboard.
    public class PersonApplicationService : BaseApplicationService<Person, PersonDTO>, IPersonApplicationService
    {
        private readonly IPersonService _personService;

        public PersonApplicationService(IMapper mapper, IPersonService personService) 
            : base(mapper, personService)
        {
            _personService = personService;
        }

        // Calcula receitas, despesas e saldo por pessoa,
        // e também o consolidado geral de todas as pessoas.
        public async Task<GeneralTotalsDTO> GetTotals()
        {
            var persons = await _personService.GetAllWithTransactions();
            var result = new GeneralTotalsDTO();

            foreach (var person in persons)
            {
                var income = person.Transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Value);
                var expense = person.Transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Value);
                
                result.PersonTotals.Add(new PersonTotalsDTO
                {
                    PersonId = person.Id,
                    Name = person.Name,
                    TotalIncome = income,
                    TotalExpense = expense,
                    Balance = income - expense
                });
            }

            result.GeneralTotalIncome = result.PersonTotals.Sum(p => p.TotalIncome);
            result.GeneralTotalExpense = result.PersonTotals.Sum(p => p.TotalExpense);
            result.GeneralBalance = result.GeneralTotalIncome - result.GeneralTotalExpense;

            return result;
        }
    }
}