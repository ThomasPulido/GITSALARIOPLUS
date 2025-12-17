using System;
using System.Collections.Generic;

namespace SalarioPlus.Models;

public partial class EmpleadoHaber
{
    public int IdempleadoHaber { get; set; }

    public int Idempleado { get; set; }

    public int Idhaber { get; set; }

    public decimal MontoHaber { get; set; }

    public virtual Empleado IdempleadoNavigation { get; set; } = null!;

    public virtual Haber IdhaberNavigation { get; set; } = null!;
}
