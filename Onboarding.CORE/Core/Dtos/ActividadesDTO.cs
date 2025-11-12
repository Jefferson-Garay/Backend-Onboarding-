using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Onboarding.CORE.Core.Dtos
{
    public class ActividadesDTO
    {
        public int IdActividad { get; set; }

        public int? IdUsuario { get; set; }

        public string? Titulo { get; set; }

        public string? Descripcion { get; set; }

        public DateTime? FechaProgramada { get; set; }

        public string? Tipo { get; set; }

        public string? Prioridad { get; set; }

        public string? Estado { get; set; }

        public DateTime? FechaCompletado { get; set; }

        public string? NombreUsuario { get; set; } // <- viene del join con Usuarios
    }

    public class CreateActividadesDTO
    {
        public int? IdUsuario { get; set; }
        public string? Titulo { get; set; }
        public string? Descripcion { get; set; }
        public DateTime? FechaProgramada { get; set; }
        public string? Tipo { get; set; }
        public string? Prioridad { get; set; }
        public string? Estado { get; set; }
    }

    public class UpdateActividadesDTO
    {
        public int IdActividad { get; set; }
        public int? IdUsuario { get; set; }
        public string? Titulo { get; set; }
        public string? Descripcion { get; set; }
        public DateTime? FechaProgramada { get; set; }
        public string? Tipo { get; set; }
        public string? Prioridad { get; set; }
        public string? Estado { get; set; }
        public DateTime? FechaCompletado { get; set; }
    }

    public class DeleteActividadesDTO
    {
        public int IdActividad { get; set; }
    }



}