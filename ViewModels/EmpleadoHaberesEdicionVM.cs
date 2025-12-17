using System.Collections.Generic;

namespace SalarioPlus.ViewModels
{
    public class EmpleadoHaberesEdicionVM
    {
        public int IdEmpleado { get; set; }
        public string NombreEmpleado { get; set; } = string.Empty;
        public decimal SalarioBase { get; set; }

        public List<HaberAsignadoViewModel> Haberes { get; set; } = new();
    }
}
