using Onboarding.CORE.Infrastructure.Data;

namespace Onboarding.CORE.Core.Interfaces
{
    public interface IUsuariosRepository
    {
        Task<Usuarios> CreateUsuariosAsync(Usuarios usuario);
        Task<bool> DeleteUsuariosAsync(int id);
        Task<IEnumerable<Usuarios>> GetAllUsuariosAsync();
        Task<Usuarios?> GetUsuariosByIdAsync(int id);
        Task<bool> UpdateUsuariosAsync(Usuarios usuario);
    }
}