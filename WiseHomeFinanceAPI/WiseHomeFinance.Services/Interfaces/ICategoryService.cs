using WiseHomeFinance.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WiseHomeFinance.Services.Interfaces
{
    public interface ICategoryService : IBaseService<Category>
    {
        Task<IList<Category>> GetAllWithTransactions();
    }
}