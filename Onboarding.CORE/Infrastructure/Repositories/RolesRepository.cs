using Microsoft.EntityFrameworkCore;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.CORE.Infrastructure.Repositories
{
    public class RolesRepository : IRolesRepository
    {
        private readonly OnboardingDbContext _context;

        public RolesRepository(OnboardingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Roles>> GetAllRolesAsync()
        {
            return await _context.Roles
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Roles?> GetRolesByIdAsync(int id)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.IdRol == id);
        }

        public async Task<Roles> CreateRolesAsync(Roles rol)
        {
            await _context.Roles.AddAsync(rol);
            await _context.SaveChangesAsync();
            return rol;
        }

        public async Task<bool> UpdateRolesAsync(Roles rol)
        {
            var existing = await _context.Roles.FindAsync(rol.IdRol);
            if (existing == null)
                return false;

            _context.Entry(existing).CurrentValues.SetValues(rol);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteRolesAsync(int id)
        {
            var rol = await _context.Roles.FindAsync(id);
            if (rol == null)
                return false;

            _context.Roles.Remove(rol);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
