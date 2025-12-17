using System;

namespace SalarioPlus.Models
{
    public class EmpleadoResetToken
    {
        public int Id { get; set; }

        public int IdEmpleado { get; set; }
        public Empleado? Empleado { get; set; }

        // Guardamos HASH del token (no el token en texto)
        public string TokenHash { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }

        public DateTime? UsedAt { get; set; }

        public bool IsUsed => UsedAt != null;
    }
}
