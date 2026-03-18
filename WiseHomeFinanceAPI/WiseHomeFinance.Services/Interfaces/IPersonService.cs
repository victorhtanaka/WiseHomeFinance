using WiseHomeFinance.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WiseHomeFinance.Services.Interfaces
{
    public interface IPersonService : IBaseService<Person>
    {
        Task<IList<Person>> GetAllWithTransactions();
    }
}