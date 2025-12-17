using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalarioPlus.Models;

public partial class Empresa
{
    public int Idempresa { get; set; }

    public string Nombre { get; set; } = null!;

    public string Nit { get; set; } = null!;

    public byte[] ContrasenaEmpresa { get; set; } = null!;

    public string Correo { get; set; }


    [NotMapped]
    public string ContrasenaEmpresaTexto { get; set; } = string.Empty;

    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
}
