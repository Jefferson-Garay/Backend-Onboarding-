using Onboarding.CORE.Infrastructure.Data;

namespace Onboarding.CORE.Core.Interfaces
{
    public interface INotificacionesEnviadasRepository
    {
        Task<NotificacionesEnviadas> CreateNotificacionesEnviadasAsync(NotificacionesEnviadas notificacionEnviada);
        Task<bool> DeleteNotificacionesEnviadasAsync(int id);
        Task<IEnumerable<NotificacionesEnviadas>> GetAllNotificacionesEnviadasAsync();
        Task<NotificacionesEnviadas?> GetNotificacionesEnviadasByIdAsync(int id);
        Task<bool> UpdateNotificacionesEnviadasAsync(NotificacionesEnviadas notificacionEnviada);
    }
}