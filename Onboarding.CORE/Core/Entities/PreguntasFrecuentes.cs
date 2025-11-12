using System;
using System.Collections.Generic;

namespace Onboarding.CORE.Infrastructure.Data;

public partial class PreguntasFrecuentes
{
    public int IdPreguntaFrecuente { get; set; }

    public string? Pregunta { get; set; }

    public string? Respuesta { get; set; }

    public string? Categoria { get; set; }

    public DateTime? FechaCreacion { get; set; }
}
