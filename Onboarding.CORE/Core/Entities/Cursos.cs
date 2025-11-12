using System;
using System.Collections.Generic;

namespace Onboarding.CORE.Infrastructure.Data;

public partial class Cursos
{
    public int IdCurso { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public string? Url { get; set; }

    public string? Categoria { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<CursosAsignados> CursosAsignados { get; set; } = new List<CursosAsignados>();
}
