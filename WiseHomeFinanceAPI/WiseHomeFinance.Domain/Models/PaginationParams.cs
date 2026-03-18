using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WiseHomeFinance.Domain.Models
{
    public class PaginationParams<T>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public IList<T>? Items { get; set; }
    }
}
