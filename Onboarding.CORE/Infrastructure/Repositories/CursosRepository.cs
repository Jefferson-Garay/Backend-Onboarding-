using Microsoft.EntityFrameworkCore;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.CORE.Infrastructure.Repositories
{
    public class CursosRepository : ICursosRepository
    {
        private readonly OnboardingDbContext _context;

        public CursosRepository(OnboardingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cursos>> GetAllCursosAsync()
        {
            return await _context.Cursos
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Cursos?> GetCursosByIdAsync(int id)
        {
            return await _context.Cursos
                .FirstOrDefaultAsync(c => c.IdCurso == id);
        }

        public async Task<Cursos> CreateCursosAsync(Cursos curso)
        {
            await _context.Cursos.AddAsync(curso);
            await _context.SaveChangesAsync();
            return curso;
        }

        public async Task<bool> UpdateCursosAsync(Cursos curso)
        {
            var existing = await _context.Cursos.FindAsync(curso.IdCurso);
            if (existing == null)
                return false;

            _context.Entry(existing).CurrentValues.SetValues(curso);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCursosAsync(int id)
        {
            var curso = await _context.Cursos.FindAsync(id);
            if (curso == null)
                return false;

            _context.Cursos.Remove(curso);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
