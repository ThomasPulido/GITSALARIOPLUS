using System;
using System.Collections.Generic;

namespace SalarioPlus.Models;

public partial class Desprendible
{
    public int Iddesprendible { get; set; }

    public decimal SalarioBase { get; set; }

    public decimal SalarioTotal { get; set; }

    public string Periodo { get; set; } = null!;

    public int Idempleado { get; set; }

    public DateTime FechaEnvio { get; set; }

    public virtual ICollection<DetalleDesprendible> DetalleDesprendibles { get; set; } = new List<DetalleDesprendible>();

    public virtual Empleado IdempleadoNavigation { get; set; } = null!;
}
