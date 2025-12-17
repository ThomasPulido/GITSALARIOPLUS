using System;

namespace SalarioPlus.Models
{
    public class EmpresaResetToken
    {
        public int Id { get; set; }

        public int IdEmpresa { get; set; }
        public string TokenHash { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime? UsedAt { get; set; }

        // navegación
        public Empresa? IdEmpresaNavigation { get; set; }

        public bool IsUsed => UsedAt != null;
    }
}
