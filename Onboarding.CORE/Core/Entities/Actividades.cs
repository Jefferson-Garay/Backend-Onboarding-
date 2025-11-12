using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Onboarding.CORE.Infrastructure.Data;

public partial class Actividades
{
    public int IdActividad { get; set; }

    public int? IdUsuario { get; set; }

    public string? Titulo { get; set; }

    public string? Descripcion { get; set; }

    public DateOnly? FechaProgramada { get; set; }

    public string? Tipo { get; set; }

    public string? Prioridad { get; set; }

    public string? Estado { get; set; }

    public DateOnly? FechaCompletado { get; set; }
    [JsonIgnore]
    public virtual Usuarios? IdUsuarioNavigation { get; set; }
}
