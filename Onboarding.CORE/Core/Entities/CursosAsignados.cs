using System;
using System.Collections.Generic;

namespace Onboarding.CORE.Infrastructure.Data;

public partial class CursosAsignados
{
    public int IdCursoAsignado { get; set; }

    public int? IdUsuario { get; set; }

    public int? IdCurso { get; set; }

    public DateTime? FechaAsignacion { get; set; }

    public string? Estado { get; set; }

    public virtual Cursos? IdCursoNavigation { get; set; }

    public virtual Usuarios? IdUsuarioNavigation { get; set; }
}
