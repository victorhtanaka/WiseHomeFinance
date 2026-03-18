namespace WiseHomeFinance.Application.Dtos
{
    public class PersonTotalsDTO
    {
        public int PersonId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal Balance { get; set; }
    }

    public class GeneralTotalsDTO
    {
        public IList<PersonTotalsDTO> PersonTotals { get; set; } = new List<PersonTotalsDTO>();
        public decimal GeneralTotalIncome { get; set; }
        public decimal GeneralTotalExpense { get; set; }
        public decimal GeneralBalance { get; set; }
    }
}