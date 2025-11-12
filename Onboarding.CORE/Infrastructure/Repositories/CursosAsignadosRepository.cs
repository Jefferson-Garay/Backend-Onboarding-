using Microsoft.EntityFrameworkCore;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.CORE.Infrastructure.Repositories
{
    public class CursosAsignadosRepository : ICursosAsignadosRepository
    {
        private readonly OnboardingDbContext _context;

        public CursosAsignadosRepository(OnboardingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CursosAsignados>> GetAllCursosAsignadosAsync()
        {
            return await _context.CursosAsignados
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<CursosAsignados?> GetCursosAsignadosByIdAsync(int id)
        {
            return await _context.CursosAsignados
                .FirstOrDefaultAsync(c => c.IdCursoAsignado == id);
        }

        public async Task<CursosAsignados> CreateCursosAsignadosAsync(CursosAsignados cursoAsignado)
        {
            await _context.CursosAsignados.AddAsync(cursoAsignado);
            await _context.SaveChangesAsync();
            return cursoAsignado;
        }

        public async Task<bool> UpdateCursosAsignadosAsync(CursosAsignados cursoAsignado)
        {
            var existing = await _context.CursosAsignados.FindAsync(cursoAsignado.IdCursoAsignado);
            if (existing == null)
                return false;

            _context.Entry(existing).CurrentValues.SetValues(cursoAsignado);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCursosAsignadosAsync(int id)
        {
            var cursoAsignado = await _context.CursosAsignados.FindAsync(id);
            if (cursoAsignado == null)
                return false;

            _context.CursosAsignados.Remove(cursoAsignado);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
