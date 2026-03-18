using WiseHomeFinance.Application.Dtos;

namespace WiseHomeFinance.Application.Interfaces
{
    public interface ICategoryApplicationService : IBaseApplicationService<CategoryDTO>
    {
        // Retorna os totais de receitas, despesas e saldo agrupados por categoria,
        // além do consolidado geral de todas as categorias.
        Task<GeneralCategoryTotalsDTO> GetCategoryTotals();
    }
}
