using Microsoft.EntityFrameworkCore;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.CORE.Infrastructure.Repositories
{
    public class InteraccionesRepository : IInteraccionesRepository
    {
        private readonly OnboardingDbContext _context;

        public InteraccionesRepository(OnboardingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Interacciones>> GetAllInteraccionesAsync()
        {
            return await _context.Interacciones
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Interacciones?> GetInteraccionesByIdAsync(int id)
        {
            return await _context.Interacciones
                .FirstOrDefaultAsync(i => i.IdInteraccion == id);
        }

        public async Task<Interacciones> CreateInteraccionesAsync(Interacciones interaccion)
        {
            await _context.Interacciones.AddAsync(interaccion);
            await _context.SaveChangesAsync();
            return interaccion;
        }

        public async Task<bool> UpdateInteraccionesAsync(Interacciones interaccion)
        {
            var existing = await _context.Interacciones.FindAsync(interaccion.IdInteraccion);
            if (existing == null)
                return false;

            _context.Entry(existing).CurrentValues.SetValues(interaccion);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteInteraccionesAsync(int id)
        {
            var interaccion = await _context.Interacciones.FindAsync(id);
            if (interaccion == null)
                return false;

            _context.Interacciones.Remove(interaccion);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
