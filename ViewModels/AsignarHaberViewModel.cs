using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace SalarioPlus.ViewModels
{
    public class AsignarHaberViewModel
    {
        public int IdEmpleado { get; set; }
        public string NombreEmpleado { get; set; } = string.Empty;
        public decimal TotalActual { get; set; }

        public int IdHaber { get; set; }
        public decimal MontoHaber { get; set; }

        public List<SelectListItem> Haberes { get; set; } = new List<SelectListItem>();
    }
}
