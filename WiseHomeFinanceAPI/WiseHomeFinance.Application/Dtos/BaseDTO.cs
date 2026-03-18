namespace WiseHomeFinance.Application.Dtos
{
    // DTO base com campos comuns compartilhados pelos objetos de transferência.
    public abstract class BaseDTO
    {
        public int Id { get; set; }
        public int? CreatedById { get; set; }
        public int? UpdatedById { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}