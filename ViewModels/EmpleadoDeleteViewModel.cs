namespace SalarioPlus.ViewModels
{
    public class EmpleadoDeleteViewModel
    {
        public SalarioPlus.Models.Empleado Empleado { get; set; } = default!;
        public DateTime? UltimaActividad { get; set; }  // último desprendible
        public int DiasInactividad { get; set; }
        public bool PuedeEliminar { get; set; }
        public string MotivoBloqueo { get; set; } = "";
    }
}
