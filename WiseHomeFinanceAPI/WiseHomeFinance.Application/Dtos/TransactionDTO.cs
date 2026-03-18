using System.ComponentModel.DataAnnotations;
using WiseHomeFinance.Domain.Enums;

namespace WiseHomeFinance.Application.Dtos
{
    public class TransactionDTO : BaseDTO
    {
        [Required]
        [MaxLength(400)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public decimal Value { get; set; }

        [Required]
        public TransactionType Type { get; set; }

        [Required]
        public int PersonId { get; set; }

        public string? PersonName { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public string? CategoryDescription { get; set; }
    }
}