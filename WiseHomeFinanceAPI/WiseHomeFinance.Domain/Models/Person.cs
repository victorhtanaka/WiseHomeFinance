using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WiseHomeFinance.Domain.Models
{
    // Entidade que representa uma pessoa cadastrada no sistema.
    public class Person : Base
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DateOnly BirthDate { get; set; }
        
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}