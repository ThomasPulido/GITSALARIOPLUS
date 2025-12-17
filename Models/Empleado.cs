using System;
using System.Collections.Generic;

namespace SalarioPlus.Models;

public partial class Empleado
{
    public int Idempleado { get; set; }

    public string Nombre { get; set; } = null!;

    public string Documento { get; set; } = null!;

    public string Contrasena { get; set; } = null!;

    public string TipoContrato { get; set; } = null!;

    public decimal SalarioBase { get; set; }

    public string Correo { get; set; } = null!;

    public int Idempresa { get; set; }

    public string? ResetToken { get; set; }
    public DateTime? ResetTokenExpira { get; set; }
    public bool ResetTokenUsado { get; set; }

    public virtual ICollection<Desprendible> Desprendibles { get; set; } = new List<Desprendible>();

    public virtual ICollection<EmpleadoHaber> EmpleadoHabers { get; set; } = new List<EmpleadoHaber>();

    public virtual Empresa IdempresaNavigation { get; set; } = null!;
}
