using Onboarding.CORE.Infrastructure.Data;

namespace Onboarding.CORE.Core.Interfaces
{
    public interface INotificacionesRepository
    {
        Task<Notificaciones> CreateNotificacionesAsync(Notificaciones notificacion);
        Task<bool> DeleteNotificacionesAsync(int id);
        Task<IEnumerable<Notificaciones>> GetAllNotificacionesAsync();
        Task<Notificaciones?> GetNotificacionesByIdAsync(int id);
        Task<bool> UpdateNotificacionesAsync(Notificaciones notificacion);
    }
}