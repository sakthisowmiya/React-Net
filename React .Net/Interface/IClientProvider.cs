using React_.Net.Models;

namespace React_.Net.Interface
{
    
        public interface IClientProvider
        {
            Task<List<Client>> GetAllAsync();
            Task<Client> GetByIdAsync(int id);
            Task<Client> AddOrUpdateAsync(Client client);
            Task<bool> DeleteAsync(int id);
        }
    

}
