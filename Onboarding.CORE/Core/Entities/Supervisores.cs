using System;
using System.Collections.Generic;

namespace Onboarding.CORE.Infrastructure.Data;

public partial class Supervisores
{
    public int IdSupervisor { get; set; }

    public string Nombre { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string? Cargo { get; set; }

    public string? Telefono { get; set; }

    public string? FotoUrl { get; set; }

    public bool Disponible { get; set; }

    public virtual ICollection<Usuarios> Usuarios { get; set; } = new List<Usuarios>();
}
