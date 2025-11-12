using Onboarding.CORE.Infrastructure.Data;

namespace Onboarding.CORE.Core.Interfaces
{
    public interface IActividadesRepository
    {
        Task<Actividades> CreateAsync(Actividades actividad);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Actividades>> GetAllAsync();
        Task<Actividades?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(Actividades actividad);
    }
}