using WiseHomeFinance.Domain.Models;
using WiseHomeFinance.Infrastructure.Data.Interfaces;
using WiseHomeFinance.Services.Interfaces;

namespace WiseHomeFinance.Services
{
    // Serviço de domínio de categorias.
    // Expõe consultas de categoria com suas transações associadas.
    public class CategoryService : BaseService<Category>, ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository) : base(categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        // Retorna categorias já acompanhadas das transações relacionadas.
        public async Task<IList<Category>> GetAllWithTransactions()
        {
            return await _categoryRepository.GetAllWithTransactions();
        }
    }
}