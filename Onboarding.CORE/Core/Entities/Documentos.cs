using System;
using System.Collections.Generic;

namespace Onboarding.CORE.Infrastructure.Data;

public partial class Documentos
{
    public int IdDocumento { get; set; }

    public string? Titulo { get; set; }

    public string? Descripcion { get; set; }

    public string? Url { get; set; }

    public string? Tipo { get; set; }

    public DateTime? FechaSubida { get; set; }

    public string? Categoria { get; set; }

    public string? Icono { get; set; }

    public bool? Seguro { get; set; }
}
