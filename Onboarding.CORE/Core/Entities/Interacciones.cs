using System;
using System.Collections.Generic;

namespace Onboarding.CORE.Infrastructure.Data;

public partial class Interacciones
{
    public int IdInteraccion { get; set; }

    public int? IdUsuario { get; set; }

    public string? Rol { get; set; }

    public string? Pregunta { get; set; }

    public string? Respuesta { get; set; }

    public string? ModeloUsado { get; set; }

    public int? TokensUsados { get; set; }

    public int? TiempoRespuestaMs { get; set; }

    public string? Contexto { get; set; }

    public DateTime? Fecha { get; set; }

    public string? FeedbackUsuario { get; set; }

    public virtual Usuarios? IdUsuarioNavigation { get; set; }
}
