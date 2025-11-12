using System;
using System.Collections.Generic;

namespace Onboarding.CORE.Infrastructure.Data;

public partial class Notificaciones
{
    public int IdNotificacion { get; set; }

    public string? Titulo { get; set; }

    public string? Mensaje { get; set; }

    public string? Tipo { get; set; }

    public int? DiasAntes { get; set; }

    public bool? Activo { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public int? IdCreadoPor { get; set; }

    public virtual Usuarios? IdCreadoPorNavigation { get; set; }

    public virtual ICollection<NotificacionesEnviadas> NotificacionesEnviadas { get; set; } = new List<NotificacionesEnviadas>();
}
