using Onboarding.CORE.Infrastructure.Data;

namespace Onboarding.CORE.Core.Interfaces
{
    public interface ICursosAsignadosRepository
    {
        Task<CursosAsignados> CreateCursosAsignadosAsync(CursosAsignados cursoAsignado);
        Task<bool> DeleteCursosAsignadosAsync(int id);
        Task<IEnumerable<CursosAsignados>> GetAllCursosAsignadosAsync();
        Task<CursosAsignados?> GetCursosAsignadosByIdAsync(int id);
        Task<bool> UpdateCursosAsignadosAsync(CursosAsignados cursoAsignado);
    }
}