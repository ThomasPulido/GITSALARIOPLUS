using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SalarioPlus.ViewModels
{
    public partial class HaberAsignadoVM
    {
        public int IdEmpleadoHaber { get; set; }
        public string NombreHaber { get; set; } = string.Empty;

        [DataType(DataType.Currency)]
        public decimal Monto { get; set; }
    }

    public class EmpleadoHaberesViewModel
    {
        public int IdEmpleado { get; set; }
        public string NombreEmpleado { get; set; } = string.Empty;

        public List<HaberAsignadoVM> HaberesAsignados { get; set; } = new();

        [DataType(DataType.Currency)]
        public decimal TotalHaberes { get; set; }

        [Display(Name = "Haber")]
        public int IdHaberSeleccionado { get; set; }

        [Display(Name = "Monto")]
        [DataType(DataType.Currency)]
        public decimal MontoNuevo { get; set; }

        public List<SelectListItem> HaberesDisponibles { get; set; } = new();
    }
}
