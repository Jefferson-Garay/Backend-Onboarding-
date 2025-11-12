using System;
using System.Collections.Generic;

namespace Onboarding.CORE.Infrastructure.Data;

public partial class Usuarios
{
    public int IdUsuario { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string? Telefono { get; set; }

    public string Contrasena { get; set; } = null!;

    public DateOnly? FechaInicio { get; set; }

    public int? IdRol { get; set; }

    public int? IdSupervisor { get; set; }

    public string? FotoUrl { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual ICollection<Actividades> Actividades { get; set; } = new List<Actividades>();

    public virtual ICollection<CursosAsignados> CursosAsignados { get; set; } = new List<CursosAsignados>();

    public virtual Roles? IdRolNavigation { get; set; }

    public virtual Supervisores? IdSupervisorNavigation { get; set; }

    public virtual ICollection<Interacciones> Interacciones { get; set; } = new List<Interacciones>();

    public virtual ICollection<Notificaciones> Notificaciones { get; set; } = new List<Notificaciones>();

    public virtual ICollection<NotificacionesEnviadas> NotificacionesEnviadas { get; set; } = new List<NotificacionesEnviadas>();

    public virtual ICollection<RespuestasChatbot> RespuestasChatbot { get; set; } = new List<RespuestasChatbot>();
}
