using System.ComponentModel.DataAnnotations;
using WiseHomeFinance.Domain.Enums;

namespace WiseHomeFinance.Application.Dtos
{
    public class CategoryDTO : BaseDTO
    {
        [Required]
        [MaxLength(400)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public CategoryContext Purpose { get; set; }
    }
}