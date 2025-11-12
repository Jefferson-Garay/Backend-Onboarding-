using Microsoft.EntityFrameworkCore;
using Onboarding.CORE.Core.Interfaces;
using Onboarding.CORE.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.CORE.Infrastructure.Repositories
{
    public class DocumentosRepository : IDocumentosRepository
    {
        private readonly OnboardingDbContext _context;

        public DocumentosRepository(OnboardingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Documentos>> GetAllDocumentosAsync()
        {
            return await _context.Documentos
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Documentos?> GetDocumentosByIdAsync(int id)
        {
            return await _context.Documentos
                .FirstOrDefaultAsync(d => d.IdDocumento == id);
        }

        public async Task<Documentos> CreateDocumentosAsync(Documentos documento)
        {
            await _context.Documentos.AddAsync(documento);
            await _context.SaveChangesAsync();
            return documento;
        }

        public async Task<bool> UpdateDocumentosAsync(Documentos documento)
        {
            var existing = await _context.Documentos.FindAsync(documento.IdDocumento);
            if (existing == null)
                return false;

            _context.Entry(existing).CurrentValues.SetValues(documento);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteDocumentosAsync(int id)
        {
            var documento = await _context.Documentos.FindAsync(id);
            if (documento == null)
                return false;

            _context.Documentos.Remove(documento);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
