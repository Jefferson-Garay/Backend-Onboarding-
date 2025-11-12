using System;
using System.Collections.Generic;

namespace Onboarding.CORE.Infrastructure.Data;

public partial class RespuestasChatbot
{
    public int IdRespuestaChatbot { get; set; }

    public string? Titulo { get; set; }

    public string? Contenido { get; set; }

    public string? Categoria { get; set; }

    public int? DiasEnvio { get; set; }

    public string? Destinatarios { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public int? IdCreadoPor { get; set; }

    public virtual Usuarios? IdCreadoPorNavigation { get; set; }
}
