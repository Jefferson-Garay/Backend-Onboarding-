using Microsoft.EntityFrameworkCore;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.CORE.Infrastructure.Repositories
{
    public class UsuariosRepository : IUsuariosRepository
    {
        private readonly OnboardingDbContext _context;

        public UsuariosRepository(OnboardingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Usuarios>> GetAllUsuariosAsync()
        {
            return await _context.Usuarios
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Usuarios?> GetUsuariosByIdAsync(int id)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.IdUsuario == id);
        }

        public async Task<Usuarios> CreateUsuariosAsync(Usuarios usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        public async Task<bool> UpdateUsuariosAsync(Usuarios usuario)
        {
            var existing = await _context.Usuarios.FindAsync(usuario.IdUsuario);
            if (existing == null)
                return false;

            _context.Entry(existing).CurrentValues.SetValues(usuario);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUsuariosAsync(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return false;

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
