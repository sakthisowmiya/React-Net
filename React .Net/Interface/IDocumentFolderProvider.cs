using React_.Net.Models;

namespace React_.Net.Interface
{
    public interface IDocumentFolderProvider
    {
        Task<List<DocumentFolder>> GetAllByClientIdAsync(int clientId);
        Task<List<DocumentFolder>> GetByParentFolderIdAsync(int clientId, int? parentFolderId);
        Task<DocumentFolder> GetByIdAsync(int id);
        Task<DocumentFolder> AddAsync(DocumentFolder folder);
        Task<DocumentFolder> UpdateAsync(DocumentFolder folder);
        Task<bool> DeleteAsync(int id);
    }
}