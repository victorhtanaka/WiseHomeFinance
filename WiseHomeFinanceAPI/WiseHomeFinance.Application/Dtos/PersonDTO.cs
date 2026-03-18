using System.ComponentModel.DataAnnotations;

namespace WiseHomeFinance.Application.Dtos
{
    public class PersonDTO : BaseDTO
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required] 
        public DateOnly BirthDate { get; set; }
    }
}