// ViewModels/EmpleadoDashboardViewModel.cs
using System;
using System.Collections.Generic;

namespace SalarioPlus.ViewModels
{
    public class EmpleadoDashboardViewModel
    {
        public int IdEmpleado { get; set; }
        public string NombreEmpleado { get; set; } = null!;
        public string NombreEmpresa { get; set; } = null!;
        public string TipoContrato { get; set; } = null!;

        public List<DesprendibleResumen> Desprendibles { get; set; } = new();
    }

    public class DesprendibleResumen
    {
        public int IdDesprendible { get; set; }
        public string Periodo { get; set; } = null!;
        public decimal SalarioBase { get; set; }
        public decimal SalarioTotal { get; set; }
        public DateTime FechaCreacion { get; set; } // Renamed to FechaCreacion to match views
    }
}
