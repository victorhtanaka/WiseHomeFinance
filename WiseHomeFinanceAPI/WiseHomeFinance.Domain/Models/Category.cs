using System.ComponentModel.DataAnnotations;
using WiseHomeFinance.Domain.Enums;

namespace WiseHomeFinance.Domain.Models
{
    // Entidade de categoria usada para classificar transações.
    public class Category : Base
    {
        [Required]
        [MaxLength(400)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public CategoryContext Purpose { get; set; }

        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}