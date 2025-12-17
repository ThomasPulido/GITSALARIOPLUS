using System.ComponentModel.DataAnnotations;
using SalarioPlus.Models; // ✅ enum TipoConcepto vive en Models

namespace SalarioPlus.ViewModels
{
    public class HaberAsignadoViewModel
    {
        public int IdHaber { get; set; }

        public string NombreHaber { get; set; } = string.Empty;

        public bool Asignado { get; set; }

        [DataType(DataType.Currency)]
        [Range(0, double.MaxValue, ErrorMessage = "El monto no puede ser negativo")]
        public decimal Monto { get; set; }

        // ✅ Tipo del concepto (SIEMPRE viene desde Models / BD)
        public TipoConcepto Tipo { get; set; } = TipoConcepto.PagoEmpleado;
    }
}
