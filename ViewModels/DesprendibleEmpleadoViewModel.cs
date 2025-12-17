using System;
using System.Collections.Generic;
using SalarioPlus.Models;

namespace SalarioPlus.ViewModels
{
    public class DesprendibleEmpleadoViewModel
    {
        public int IdDesprendible { get; set; }
        public string Periodo { get; set; } = string.Empty;
        public DateTime FechaEnvio { get; set; }

        public int IdEmpleado { get; set; }

        public string NombreEmpleado { get; set; } = string.Empty;
        public string NombreEmpresa { get; set; } = string.Empty;
        public string TipoContrato { get; set; } = string.Empty;

        // 👉 SOLO IMPONIBLES
        public decimal SalarioBase { get; set; }

        // 👉 NETO A PAGAR (Imponibles - Deducciones)
        public decimal SalarioTotal { get; set; }

        // 👉 Lista completa, clasificada por Tipo
        public List<DesprendibleDetalleItemVM> Detalles { get; set; } = new();
    }

    public class DesprendibleDetalleItemVM
    {
        public string NombreHaber { get; set; } = string.Empty;
        public decimal Monto { get; set; }

        // 👈 CLAVE para separar ingresos / extras / deducciones
        public TipoConcepto Tipo { get; set; }
    }
}
