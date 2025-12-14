//namespace React_.Net.Interface
//{
//    public interface IDocumentProvider
//    {
//    }
//}
using React_.Net.Models;

namespace React_.Net.Interface
{
    public interface IDocumentProvider
    {
        Task<List<Document>> GetAllByClientIdAsync(int clientId);
        Task<Document> GetByIdAsync(int id);
        Task<Document> AddAsync(Document document);
        Task<bool> DeleteAsync(int id);
    }
}