using System.Collections.Generic;

namespace SalarioPlus.Models
{
    public partial class Haber
    {
        public int Idhaber { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }

        // ✅ CLAVE: se guarda en BD
        public TipoConcepto TipoConcepto { get; set; }

        public virtual ICollection<DetalleDesprendible> DetalleDesprendibles { get; set; } = new List<DetalleDesprendible>();
        public virtual ICollection<EmpleadoHaber> EmpleadoHabers { get; set; } = new List<EmpleadoHaber>();
    }
}
