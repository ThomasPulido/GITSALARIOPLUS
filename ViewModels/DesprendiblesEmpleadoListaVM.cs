using System;
using System.Collections.Generic;

namespace SalarioPlus.ViewModels
{
    /// <summary>
    /// Representa un desprendible individual dentro del listado del empleado.
    /// </summary>
    public class DesprendibleEmpleadoListaItemVM
    {
        public int IdDesprendible { get; set; }

        public string Periodo { get; set; } = string.Empty;

        public decimal SalarioBase { get; set; }

        public decimal SalarioTotal { get; set; }

        public DateTime FechaEnvio { get; set; }
    }

    /// <summary>
    /// ViewModel principal para la vista donde se listan todos los desprendibles del empleado.
    /// </summary>
    public class DesprendiblesEmpleadoListaVM
    {
        public int IdEmpleado { get; set; }

        public string NombreEmpleado { get; set; } = string.Empty;

        public string NombreEmpresa { get; set; } = string.Empty;

        /// <summary>
        /// Lista de todos los desprendibles enviados al empleado.
        /// </summary>
        public List<DesprendibleEmpleadoListaItemVM> Desprendibles { get; set; } = new();

        /// <summary>
        /// Cantidad total de desprendibles enviados (útil para mostrar en la UI).
        /// </summary>
        public int TotalDesprendibles => Desprendibles?.Count ?? 0;
    }
}
