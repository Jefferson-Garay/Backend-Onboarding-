using Microsoft.EntityFrameworkCore;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.CORE.Infrastructure.Repositories
{
    public class SupervisoresRepository : ISupervisoresRepository
    {
        private readonly OnboardingDbContext _context;

        public SupervisoresRepository(OnboardingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Supervisores>> GetAllSupervisoresAsync()
        {
            return await _context.Supervisores
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Supervisores?> GetSupervisoresByIdAsync(int id)
        {
            return await _context.Supervisores
                .FirstOrDefaultAsync(s => s.IdSupervisor == id);
        }

        public async Task<Supervisores> CreateSupervisoresAsync(Supervisores supervisor)
        {
            await _context.Supervisores.AddAsync(supervisor);
            await _context.SaveChangesAsync();
            return supervisor;
        }

        public async Task<bool> UpdateSupervisoresAsync(Supervisores supervisor)
        {
            var existing = await _context.Supervisores.FindAsync(supervisor.IdSupervisor);
            if (existing == null)
                return false;

            _context.Entry(existing).CurrentValues.SetValues(supervisor);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteSupervisoresAsync(int id)
        {
            var supervisor = await _context.Supervisores.FindAsync(id);
            if (supervisor == null)
                return false;

            _context.Supervisores.Remove(supervisor);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
