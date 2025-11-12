using Onboarding.CORE.Infrastructure.Data;

namespace Onboarding.CORE.Core.Interfaces
{
    public interface ICursosRepository
    {
        Task<Cursos> CreateCursosAsync(Cursos curso);
        Task<bool> DeleteCursosAsync(int id);
        Task<IEnumerable<Cursos>> GetAllCursosAsync();
        Task<Cursos?> GetCursosByIdAsync(int id);
        Task<bool> UpdateCursosAsync(Cursos curso);
    }
}