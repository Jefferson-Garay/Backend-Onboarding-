using Microsoft.EntityFrameworkCore;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.CORE.Infrastructure.Repositories
{
    public class DashboardMetricasRepository : IDashboardMetricasRepository
    {
        private readonly OnboardingDbContext _context;

        public DashboardMetricasRepository(OnboardingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DashboardMetricas>> GetAllDashboardMetricasAsync()
        {
            return await _context.DashboardMetricas
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<DashboardMetricas?> GetDashboardMetricasByIdAsync(int id)
        {
            return await _context.DashboardMetricas
                .FirstOrDefaultAsync(d => d.IdDashboardMetrica == id);
        }

        public async Task<DashboardMetricas> CreateDashboardMetricasAsync(DashboardMetricas metricas)
        {
            await _context.DashboardMetricas.AddAsync(metricas);
            await _context.SaveChangesAsync();
            return metricas;
        }

        public async Task<bool> UpdateDashboardMetricasAsync(DashboardMetricas metricas)
        {
            var existing = await _context.DashboardMetricas.FindAsync(metricas.IdDashboardMetrica);
            if (existing == null)
                return false;

            _context.Entry(existing).CurrentValues.SetValues(metricas);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteDashboardMetricasAsync(int id)
        {
            var metricas = await _context.DashboardMetricas.FindAsync(id);
            if (metricas == null)
                return false;

            _context.DashboardMetricas.Remove(metricas);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
