using AutoMapper;
using WiseHomeFinance.Application.Dtos;
using WiseHomeFinance.Application.Interfaces;
using WiseHomeFinance.Domain.Enums;
using WiseHomeFinance.Domain.Models;
using WiseHomeFinance.Services.Interfaces;

namespace WiseHomeFinance.Application
{
    // Serviço de aplicação de categorias.
    // Responsável por operações CRUD e pelo cálculo de totais por categoria.
    public class CategoryApplicationService : BaseApplicationService<Category, CategoryDTO>, ICategoryApplicationService
    {
        // Referência tipada para acessar consultas específicas de categoria com transações.
        private readonly ICategoryService _categoryService;

        public CategoryApplicationService(IMapper mapper, ICategoryService categoryService)
            : base(mapper, categoryService)
        {
            _categoryService = categoryService;
        }

        // Agrega receitas, despesas e saldo de cada categoria,
        // gerando também o consolidado geral do sistema.
        public async Task<GeneralCategoryTotalsDTO> GetCategoryTotals()
        {
            var categories = await _categoryService.GetAllWithTransactions();
            var result = new GeneralCategoryTotalsDTO();

            foreach (var category in categories)
            {
                var income  = category.Transactions
                    .Where(t => t.Type == TransactionType.Income)
                    .Sum(t => t.Value);

                var expense = category.Transactions
                    .Where(t => t.Type == TransactionType.Expense)
                    .Sum(t => t.Value);

                result.CategoryTotals.Add(new CategoryTotalsDTO
                {
                    CategoryId   = category.Id,
                    Description  = category.Description,
                    Purpose      = category.Purpose,
                    TotalIncome  = income,
                    TotalExpense = expense,
                    Balance      = income - expense
                });
            }

            result.GeneralTotalIncome  = result.CategoryTotals.Sum(c => c.TotalIncome);
            result.GeneralTotalExpense = result.CategoryTotals.Sum(c => c.TotalExpense);
            result.GeneralBalance      = result.GeneralTotalIncome - result.GeneralTotalExpense;

            return result;
        }
    }
}
