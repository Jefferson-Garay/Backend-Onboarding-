using Microsoft.EntityFrameworkCore;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.CORE.Infrastructure.Repositories
{
    public class RecursosRepository : IRecursosRepository
    {
        private readonly OnboardingDbContext _context;

        public RecursosRepository(OnboardingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Recursos>> GetAllRecursosAsync()
        {
            return await _context.Recursos
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Recursos?> GetRecursosByIdAsync(int id)
        {
            return await _context.Recursos
                .FirstOrDefaultAsync(r => r.IdRecurso == id);
        }

        public async Task<Recursos> CreateRecursosAsync(Recursos recurso)
        {
            await _context.Recursos.AddAsync(recurso);
            await _context.SaveChangesAsync();
            return recurso;
        }

        public async Task<bool> UpdateRecursosAsync(Recursos recurso)
        {
            var existing = await _context.Recursos.FindAsync(recurso.IdRecurso);
            if (existing == null)
                return false;

            _context.Entry(existing).CurrentValues.SetValues(recurso);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteRecursosAsync(int id)
        {
            var recurso = await _context.Recursos.FindAsync(id);
            if (recurso == null)
                return false;

            _context.Recursos.Remove(recurso);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
