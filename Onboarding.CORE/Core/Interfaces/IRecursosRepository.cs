using Onboarding.CORE.Infrastructure.Data;

namespace Onboarding.CORE.Core.Interfaces
{
    public interface IRecursosRepository
    {
        Task<Recursos> CreateRecursosAsync(Recursos recurso);
        Task<bool> DeleteRecursosAsync(int id);
        Task<IEnumerable<Recursos>> GetAllRecursosAsync();
        Task<Recursos?> GetRecursosByIdAsync(int id);
        Task<bool> UpdateRecursosAsync(Recursos recurso);
    }
}