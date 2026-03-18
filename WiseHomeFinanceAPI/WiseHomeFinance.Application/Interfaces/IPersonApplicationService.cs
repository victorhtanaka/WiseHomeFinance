using WiseHomeFinance.Application.Dtos;

namespace WiseHomeFinance.Application.Interfaces
{
    public interface IPersonApplicationService : IBaseApplicationService<PersonDTO>
    {
        Task<GeneralTotalsDTO> GetTotals();
    }
}