using System;
using System.Collections.Generic;

namespace Onboarding.CORE.Infrastructure.Data;

public partial class Recursos
{
    public int IdRecurso { get; set; }

    public string? Categoria { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public string? Url { get; set; }

    public string? Icono { get; set; }

    public bool? Seguro { get; set; }
}
