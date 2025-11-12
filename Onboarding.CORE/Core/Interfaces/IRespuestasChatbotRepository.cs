using Onboarding.CORE.Infrastructure.Data;

namespace Onboarding.CORE.Core.Interfaces
{
    public interface IRespuestasChatbotRepository
    {
        Task<RespuestasChatbot> CreateRespuestasChatbotAsync(RespuestasChatbot respuesta);
        Task<bool> DeleteRespuestasChatbotAsync(int id);
        Task<IEnumerable<RespuestasChatbot>> GetAllRespuestasChatbotAsync();
        Task<RespuestasChatbot?> GetRespuestasChatbotByIdAsync(int id);
        Task<bool> UpdateRespuestasChatbotAsync(RespuestasChatbot respuesta);
    }
}