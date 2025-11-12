using Microsoft.EntityFrameworkCore;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.CORE.Infrastructure.Repositories
{
    public class NotificacionesRepository : INotificacionesRepository
    {
        private readonly OnboardingDbContext _context;

        public NotificacionesRepository(OnboardingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Notificaciones>> GetAllNotificacionesAsync()
        {
            return await _context.Notificaciones
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Notificaciones?> GetNotificacionesByIdAsync(int id)
        {
            return await _context.Notificaciones
                .FirstOrDefaultAsync(n => n.IdNotificacion == id);
        }

        public async Task<Notificaciones> CreateNotificacionesAsync(Notificaciones notificacion)
        {
            await _context.Notificaciones.AddAsync(notificacion);
            await _context.SaveChangesAsync();
            return notificacion;
        }

        public async Task<bool> UpdateNotificacionesAsync(Notificaciones notificacion)
        {
            var existing = await _context.Notificaciones.FindAsync(notificacion.IdNotificacion);
            if (existing == null)
                return false;

            _context.Entry(existing).CurrentValues.SetValues(notificacion);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteNotificacionesAsync(int id)
        {
            var notificacion = await _context.Notificaciones.FindAsync(id);
            if (notificacion == null)
                return false;

            _context.Notificaciones.Remove(notificacion);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
