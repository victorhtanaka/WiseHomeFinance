using WiseHomeFinance.Domain.Enums;

namespace WiseHomeFinance.Application.Dtos
{
    
    // Totais de receitas, despesas e saldo de uma categoria específica.
    public class CategoryTotalsDTO
    {
        public int             CategoryId   { get; set; }
        public string          Description  { get; set; } = string.Empty;
        public CategoryContext Purpose      { get; set; }
        public decimal         TotalIncome  { get; set; }
        public decimal         TotalExpense { get; set; }
        public decimal         Balance      { get; set; }
    }

    
    // Agrega os totais de todas as categorias e expõe o consolidado geral.
    public class GeneralCategoryTotalsDTO
    {
        public IList<CategoryTotalsDTO> CategoryTotals       { get; set; } = new List<CategoryTotalsDTO>();
        public decimal                  GeneralTotalIncome   { get; set; }
        public decimal                  GeneralTotalExpense  { get; set; }
        public decimal                  GeneralBalance       { get; set; }
    }
}
