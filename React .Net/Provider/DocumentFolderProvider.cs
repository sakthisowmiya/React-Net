using React_.Net.Data;
using React_.Net.Models;
using React_.Net.Interface;
using Microsoft.EntityFrameworkCore;

namespace React_.Net.Provider
{
    public class DocumentFolderProvider : IDocumentFolderProvider
    {
        private readonly ApplicationDbContext _context;

        public DocumentFolderProvider(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<DocumentFolder>> GetAllByClientIdAsync(int clientId)
        {
            return await _context.DocumentFolders
                .Where(f => f.ClientId == clientId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<DocumentFolder>> GetByParentFolderIdAsync(int clientId, int? parentFolderId)
        {
            return await _context.DocumentFolders
                .Where(f => f.ClientId == clientId && f.ParentFolderId == parentFolderId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<DocumentFolder> GetByIdAsync(int id)
        {
            return await _context.DocumentFolders.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<DocumentFolder> AddAsync(DocumentFolder folder)
        {
            folder.CreatedOn = DateTime.UtcNow;
            folder.ModifiedOn = DateTime.UtcNow;
            folder.CreatedBy = string.IsNullOrEmpty(folder.CreatedBy) ? "System" : folder.CreatedBy;
            folder.ModifiedBy = string.IsNullOrEmpty(folder.ModifiedBy) ? "System" : folder.ModifiedBy;

            _context.DocumentFolders.Add(folder);
            await _context.SaveChangesAsync();
            return folder;
        }

        public async Task<DocumentFolder> UpdateAsync(DocumentFolder folder)
        {
            var existing = await _context.DocumentFolders.FirstOrDefaultAsync(x => x.Id == folder.Id);
            if (existing == null)
                return null;

            existing.FolderName = folder.FolderName;
            existing.ModifiedOn = DateTime.UtcNow;
            existing.ModifiedBy = string.IsNullOrEmpty(folder.ModifiedBy) ? "System" : folder.ModifiedBy;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var folder = await _context.DocumentFolders.FirstOrDefaultAsync(x => x.Id == id);
            if (folder == null)
                return false;

            _context.DocumentFolders.Remove(folder);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}