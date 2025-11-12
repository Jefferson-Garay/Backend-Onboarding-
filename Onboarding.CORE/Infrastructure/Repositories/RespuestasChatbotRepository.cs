using Microsoft.EntityFrameworkCore;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.CORE.Infrastructure.Repositories
{
    public class RespuestasChatbotRepository : IRespuestasChatbotRepository
    {
        private readonly OnboardingDbContext _context;

        public RespuestasChatbotRepository(OnboardingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RespuestasChatbot>> GetAllRespuestasChatbotAsync()
        {
            return await _context.RespuestasChatbot
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<RespuestasChatbot?> GetRespuestasChatbotByIdAsync(int id)
        {
            return await _context.RespuestasChatbot
                .FirstOrDefaultAsync(r => r.IdRespuestaChatbot == id);
        }

        public async Task<RespuestasChatbot> CreateRespuestasChatbotAsync(RespuestasChatbot respuesta)
        {
            await _context.RespuestasChatbot.AddAsync(respuesta);
            await _context.SaveChangesAsync();
            return respuesta;
        }

        public async Task<bool> UpdateRespuestasChatbotAsync(RespuestasChatbot respuesta)
        {
            var existing = await _context.RespuestasChatbot.FindAsync(respuesta.IdRespuestaChatbot);
            if (existing == null)
                return false;

            _context.Entry(existing).CurrentValues.SetValues(respuesta);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteRespuestasChatbotAsync(int id)
        {
            var respuesta = await _context.RespuestasChatbot.FindAsync(id);
            if (respuesta == null)
                return false;

            _context.RespuestasChatbot.Remove(respuesta);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
