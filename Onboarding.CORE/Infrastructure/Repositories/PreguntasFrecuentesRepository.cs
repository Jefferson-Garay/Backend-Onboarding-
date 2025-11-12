using Microsoft.EntityFrameworkCore;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.CORE.Infrastructure.Repositories
{
    public class PreguntasFrecuentesRepository : IPreguntasFrecuentesRepository
    {
        private readonly OnboardingDbContext _context;

        public PreguntasFrecuentesRepository(OnboardingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PreguntasFrecuentes>> GetAllPreguntasFrecuentesAsync()
        {
            return await _context.PreguntasFrecuentes
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<PreguntasFrecuentes?> GetPreguntasFrecuentesByIdAsync(int id)
        {
            return await _context.PreguntasFrecuentes
                .FirstOrDefaultAsync(p => p.IdPreguntaFrecuente == id);
        }

        public async Task<PreguntasFrecuentes> CreatePreguntasFrecuentesAsync(PreguntasFrecuentes pregunta)
        {
            await _context.PreguntasFrecuentes.AddAsync(pregunta);
            await _context.SaveChangesAsync();
            return pregunta;
        }

        public async Task<bool> UpdatePreguntasFrecuentesAsync(PreguntasFrecuentes pregunta)
        {
            var existing = await _context.PreguntasFrecuentes.FindAsync(pregunta.IdPreguntaFrecuente);
            if (existing == null)
                return false;

            _context.Entry(existing).CurrentValues.SetValues(pregunta);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePreguntasFrecuentesAsync(int id)
        {
            var pregunta = await _context.PreguntasFrecuentes.FindAsync(id);
            if (pregunta == null)
                return false;

            _context.PreguntasFrecuentes.Remove(pregunta);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
