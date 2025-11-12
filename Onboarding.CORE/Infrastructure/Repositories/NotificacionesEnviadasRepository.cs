using Microsoft.EntityFrameworkCore;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.CORE.Infrastructure.Repositories
{
    public class NotificacionesEnviadasRepository : INotificacionesEnviadasRepository
    {
        private readonly OnboardingDbContext _context;

        public NotificacionesEnviadasRepository(OnboardingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<NotificacionesEnviadas>> GetAllNotificacionesEnviadasAsync()
        {
            return await _context.NotificacionesEnviadas
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<NotificacionesEnviadas?> GetNotificacionesEnviadasByIdAsync(int id)
        {
            return await _context.NotificacionesEnviadas
                .FirstOrDefaultAsync(n => n.IdNotificacionEnviada == id);
        }

        public async Task<NotificacionesEnviadas> CreateNotificacionesEnviadasAsync(NotificacionesEnviadas notificacionEnviada)
        {
            await _context.NotificacionesEnviadas.AddAsync(notificacionEnviada);
            await _context.SaveChangesAsync();
            return notificacionEnviada;
        }

        public async Task<bool> UpdateNotificacionesEnviadasAsync(NotificacionesEnviadas notificacionEnviada)
        {
            var existing = await _context.NotificacionesEnviadas.FindAsync(notificacionEnviada.IdNotificacionEnviada);
            if (existing == null)
                return false;

            _context.Entry(existing).CurrentValues.SetValues(notificacionEnviada);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteNotificacionesEnviadasAsync(int id)
        {
            var notificacionEnviada = await _context.NotificacionesEnviadas.FindAsync(id);
            if (notificacionEnviada == null)
                return false;

            _context.NotificacionesEnviadas.Remove(notificacionEnviada);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
