using Onboarding.CORE.Infrastructure.Data;

namespace Onboarding.CORE.Core.Interfaces
{
    public interface IDocumentosRepository
    {
        Task<Documentos> CreateDocumentosAsync(Documentos documento);
        Task<bool> DeleteDocumentosAsync(int id);
        Task<IEnumerable<Documentos>> GetAllDocumentosAsync();
        Task<Documentos?> GetDocumentosByIdAsync(int id);
        Task<bool> UpdateDocumentosAsync(Documentos documento);
    }
}