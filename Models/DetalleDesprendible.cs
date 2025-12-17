using System;
using System.Collections.Generic;

namespace SalarioPlus.Models;

public partial class DetalleDesprendible
{
    public int Iddetalle { get; set; }

    public int Iddesprendible { get; set; }

    public int Idhaber { get; set; }

    public decimal Monto { get; set; }

    public virtual Desprendible IddesprendibleNavigation { get; set; } = null!;

    public virtual Haber IdhaberNavigation { get; set; } = null!;
}
