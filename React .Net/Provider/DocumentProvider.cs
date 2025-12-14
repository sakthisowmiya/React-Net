using React_.Net.Data;
using React_.Net.Models;
using React_.Net.Interface;
using Microsoft.EntityFrameworkCore;

namespace React_.Net.Provider
{
    public class DocumentProvider : IDocumentProvider
    {
        private readonly ApplicationDbContext _context;

        public DocumentProvider(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Document>> GetAllByClientIdAsync(int clientId)
        {
            return await _context.Documents
                .Where(d => d.ClientId == clientId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Document> GetByIdAsync(int id)
        {
            return await _context.Documents.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Document> AddAsync(Document document)
        {
            document.CreatedOn = DateTime.UtcNow;
            document.ModifiedOn = DateTime.UtcNow;
            document.CreatedBy = string.IsNullOrEmpty(document.CreatedBy) ? "System" : document.CreatedBy;
            document.ModifiedBy = string.IsNullOrEmpty(document.ModifiedBy) ? "System" : document.ModifiedBy;

            _context.Documents.Add(document);
            await _context.SaveChangesAsync();
            return document;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var document = await _context.Documents.FirstOrDefaultAsync(x => x.Id == id);
            if (document == null)
                return false;

            _context.Documents.Remove(document);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}