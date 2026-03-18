using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WiseHomeFinance.Domain.Enums;

namespace WiseHomeFinance.Domain.Models
{
    // Entidade de transação que registra uma movimentação de receita ou despesa.
    public class Transaction : Base
    {
        [Required]
        [MaxLength(400)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public decimal Value { get; set; }

        [Required]
        public TransactionType Type { get; set; }

        [Required]
        [ForeignKey("Person")]
        public int PersonId { get; set; }
        public virtual Person? Person { get; set; }

        [Required]
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public virtual Category? Category { get; set; }
    }
}