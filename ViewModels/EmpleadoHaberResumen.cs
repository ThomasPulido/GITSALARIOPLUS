namespace SalarioPlus.ViewModels
{
    public class EmpleadoHaberResumen
    {
        public int IdEmpleado { get; set; }
        public string NombreEmpleado { get; set; } = string.Empty;

        public decimal TotalHaberes { get; set; }
    }
}
