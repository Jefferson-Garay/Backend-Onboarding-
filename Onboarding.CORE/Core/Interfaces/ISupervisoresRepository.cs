using Onboarding.CORE.Infrastructure.Data;

namespace Onboarding.CORE.Core.Interfaces
{
    public interface ISupervisoresRepository
    {
        Task<Supervisores> CreateSupervisoresAsync(Supervisores supervisor);
        Task<bool> DeleteSupervisoresAsync(int id);
        Task<IEnumerable<Supervisores>> GetAllSupervisoresAsync();
        Task<Supervisores?> GetSupervisoresByIdAsync(int id);
        Task<bool> UpdateSupervisoresAsync(Supervisores supervisor);
    }
}