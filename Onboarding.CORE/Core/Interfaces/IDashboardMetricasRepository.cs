using Onboarding.CORE.Infrastructure.Data;

namespace Onboarding.CORE.Core.Interfaces
{
    public interface IDashboardMetricasRepository
    {
        Task<DashboardMetricas> CreateDashboardMetricasAsync(DashboardMetricas metricas);
        Task<bool> DeleteDashboardMetricasAsync(int id);
        Task<IEnumerable<DashboardMetricas>> GetAllDashboardMetricasAsync();
        Task<DashboardMetricas?> GetDashboardMetricasByIdAsync(int id);
        Task<bool> UpdateDashboardMetricasAsync(DashboardMetricas metricas);
    }
}