using Microsoft.EntityFrameworkCore;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Onboarding.CORE.Infrastructure.Repositories
{
    public class ActividadesRepository : IActividadesRepository
    {
        private readonly OnboardingDbContext _context;

        public ActividadesRepository(OnboardingDbContext context)
        {
            _context = context;
        }

        //Get all ActividadesAsincronico
        public async Task<IEnumerable<Actividades>> GetAllAsync()
        {
            return await _context.Actividades
                .AsNoTracking() // Optimiza lectura
                .Include(a => a.IdUsuarioNavigation) // Incluye usuario si deseas
                .ToListAsync();
        }

        //get por Id
        public async Task<Actividades?> GetByIdAsync(int id)
        {
            return await _context.Actividades
                .Include(a => a.IdUsuarioNavigation)
                .FirstOrDefaultAsync(a => a.IdActividad == id);
        }

        //crear
        public async Task<Actividades> CreateAsync(Actividades actividad)
        {
            await _context.Actividades.AddAsync(actividad);
            await _context.SaveChangesAsync();
            return actividad;
        }

        //update
        public async Task<bool> UpdateAsync(Actividades actividad)
        {
            var existing = await _context.Actividades.FindAsync(actividad.IdActividad);

            if (existing == null)
                return false;

            _context.Entry(existing).CurrentValues.SetValues(actividad);
            await _context.SaveChangesAsync();
            return true;
        }

        //delete
        public async Task<bool> DeleteAsync(int id)
        {
            var actividad = await _context.Actividades.FindAsync(id);
            if (actividad == null)
                return false;

            _context.Actividades.Remove(actividad);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
