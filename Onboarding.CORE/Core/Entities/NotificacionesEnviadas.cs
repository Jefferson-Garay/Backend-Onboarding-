using System;
using System.Collections.Generic;

namespace Onboarding.CORE.Infrastructure.Data;

public partial class NotificacionesEnviadas
{
    public int IdNotificacionEnviada { get; set; }

    public int? IdNotificacion { get; set; }

    public int? IdUsuario { get; set; }

    public DateTime? FechaEnvio { get; set; }

    public string? Estado { get; set; }

    public virtual Notificaciones? IdNotificacionNavigation { get; set; }

    public virtual Usuarios? IdUsuarioNavigation { get; set; }
}
