using System;
using System.Collections.Generic;

namespace SalarioPlus.ViewModels
{
    /// <summary>
    /// ViewModel para la pantalla de filtro de desprendibles.
    /// Usa la misma clase DesprendibleResumen que ya tienes
    /// en EmpleadoDashboardViewModel.cs
    /// </summary>
    public class DesprendiblesFiltroViewModel
    {
        public int IdEmpleado { get; set; }

        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        public List<DesprendibleResumen> Desprendibles { get; set; } = new();
    }
}
