using System;
using System.ComponentModel.DataAnnotations;

namespace WiseHomeFinance.Domain.Models
{
    // Entidade base com campos de auditoria comuns aos modelos de domínio.
    public abstract class Base
    {
        [Key]
        public int Id { get; set; }
        
        public int? CreatedById { get; set; }
        public int? UpdatedById { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsDeleted { get; set; }

        // Marca a entidade como atualizada, registrando data/hora e usuário.
        public void MarkAsUpdated(int? userId = null)
        {
            UpdatedAt = DateTime.UtcNow;
            UpdatedById = userId;
        }

        // Realiza exclusão lógica da entidade.
        public void SoftDelete(int? userId = null)
        {
            IsDeleted = true;
            MarkAsUpdated(userId);
        }
    }
}
