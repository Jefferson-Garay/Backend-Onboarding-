using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Onboarding.CORE.Core.Dtos;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;

namespace Onboarding.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActividadesController : ControllerBase
    {
        private readonly IActividadesRepository _actividadesRepository;
        public ActividadesController(IActividadesRepository actividadesRepository)
        {
            _actividadesRepository = actividadesRepository;
        }
        // Action methods for CRUD operations would go here

        [HttpGet("GetAllActividades")]
        public async Task<IActionResult> GetAllActividades()
        {
            var actividades = await _actividadesRepository.GetAllAsync();

            // Mapeo manual a DTO
            var dtoList = actividades.Select(a => new ActividadesDTO
            {
                IdActividad = a.IdActividad,
                IdUsuario = a.IdUsuario,
                Titulo = a.Titulo,
                Descripcion = a.Descripcion,
                FechaProgramada = a.FechaProgramada.HasValue ? a.FechaProgramada.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,
                Tipo = a.Tipo,
                Prioridad = a.Prioridad,
                Estado = a.Estado,
                FechaCompletado = a.FechaCompletado.HasValue ? a.FechaCompletado.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,
                NombreUsuario = a.IdUsuarioNavigation?.Nombre
            });

            return Ok(dtoList);
        }


        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var actividad = await _actividadesRepository.GetByIdAsync(id);
            if (actividad == null)
                return NotFound();

            var dto = new ActividadesDTO
            {
                IdActividad = actividad.IdActividad,
                IdUsuario = actividad.IdUsuario,
                Titulo = actividad.Titulo,
                Descripcion = actividad.Descripcion,
                FechaProgramada = actividad.FechaProgramada?.ToDateTime(TimeOnly.MinValue),
                Tipo = actividad.Tipo,
                Prioridad = actividad.Prioridad,
                Estado = actividad.Estado,
                FechaCompletado = actividad.FechaCompletado?.ToDateTime(TimeOnly.MinValue),
                NombreUsuario = actividad.IdUsuarioNavigation?.Nombre
            };

            return Ok(dto);
        }

        //  Crear nueva actividad
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateActividadesDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var actividad = new Actividades
            {
                IdUsuario = dto.IdUsuario,
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                FechaProgramada = dto.FechaProgramada.HasValue ? DateOnly.FromDateTime(dto.FechaProgramada.Value) : null,
                Tipo = dto.Tipo,
                Prioridad = dto.Prioridad,
                Estado = dto.Estado
            };

            var nuevaActividad = await _actividadesRepository.CreateAsync(actividad);
            return CreatedAtAction(nameof(GetById), new { id = nuevaActividad.IdActividad }, nuevaActividad);
        }

        //  Actualizar una actividad existente
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateActividadesDTO dto)
        {
            if (id != dto.IdActividad)
                return BadRequest(new { message = "El ID no coincide con la actividad" });

            var actividad = new Actividades
            {
                IdActividad = dto.IdActividad,
                IdUsuario = dto.IdUsuario,
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                FechaProgramada = dto.FechaProgramada.HasValue ? DateOnly.FromDateTime(dto.FechaProgramada.Value) : null,
                Tipo = dto.Tipo,
                Prioridad = dto.Prioridad,
                Estado = dto.Estado,
                FechaCompletado = dto.FechaCompletado.HasValue ? DateOnly.FromDateTime(dto.FechaCompletado.Value) : null
            };

            var actualizado = await _actividadesRepository.UpdateAsync(actividad);
            if (!actualizado)
                return NotFound(new { message = "Actividad no encontrada" });

            return Ok(new { message = "Actividad actualizada correctamente" });
        }

        //  Eliminar una actividad
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _actividadesRepository.DeleteAsync(id);
            if (!eliminado)
                return NotFound(new { message = "Actividad no encontrada" });

            return Ok(new { message = "Actividad eliminada correctamente" });
        }

    }
}
