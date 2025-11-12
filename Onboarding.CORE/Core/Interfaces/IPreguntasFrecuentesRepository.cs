using Onboarding.CORE.Infrastructure.Data;

namespace Onboarding.CORE.Core.Interfaces
{
    public interface IPreguntasFrecuentesRepository
    {
        Task<PreguntasFrecuentes> CreatePreguntasFrecuentesAsync(PreguntasFrecuentes pregunta);
        Task<bool> DeletePreguntasFrecuentesAsync(int id);
        Task<IEnumerable<PreguntasFrecuentes>> GetAllPreguntasFrecuentesAsync();
        Task<PreguntasFrecuentes?> GetPreguntasFrecuentesByIdAsync(int id);
        Task<bool> UpdatePreguntasFrecuentesAsync(PreguntasFrecuentes pregunta);
    }
}