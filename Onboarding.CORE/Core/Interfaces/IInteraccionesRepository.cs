using Onboarding.CORE.Infrastructure.Data;

namespace Onboarding.CORE.Core.Interfaces
{
    public interface IInteraccionesRepository
    {
        Task<Interacciones> CreateInteraccionesAsync(Interacciones interaccion);
        Task<bool> DeleteInteraccionesAsync(int id);
        Task<IEnumerable<Interacciones>> GetAllInteraccionesAsync();
        Task<Interacciones?> GetInteraccionesByIdAsync(int id);
        Task<bool> UpdateInteraccionesAsync(Interacciones interaccion);
    }
}