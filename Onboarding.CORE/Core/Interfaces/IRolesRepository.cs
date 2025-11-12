using Onboarding.CORE.Infrastructure.Data;

namespace Onboarding.CORE.Core.Interfaces
{
    public interface IRolesRepository
    {
        Task<Roles> CreateRolesAsync(Roles rol);
        Task<bool> DeleteRolesAsync(int id);
        Task<IEnumerable<Roles>> GetAllRolesAsync();
        Task<Roles?> GetRolesByIdAsync(int id);
        Task<bool> UpdateRolesAsync(Roles rol);
    }
}