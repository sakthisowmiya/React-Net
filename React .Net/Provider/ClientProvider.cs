using React_.Net.Data;
using React_.Net.Models;
using React_.Net.Interface;
using Microsoft.EntityFrameworkCore;

namespace React_.Net.Provider
{
    public class ClientProvider : IClientProvider
    {
        private readonly ApplicationDbContext _context;

        public ClientProvider(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Client>> GetAllAsync()
        {
            return await _context.Clients.AsNoTracking().ToListAsync();
        }

        public async Task<Client> GetByIdAsync(int id)
        {
            return await _context.Clients.FirstOrDefaultAsync(x => x.Id == id);
        }

        // Add & Edit in same function
        public async Task<Client> AddOrUpdateAsync(Client client)
        {
            if (client.Id == 0)
            {
                // This is a new client
                client.CreatedOn = DateTime.UtcNow;
                client.ModifiedOn = DateTime.UtcNow;
                client.CreatedBy = string.IsNullOrEmpty(client.CreatedBy) ? "System" : client.CreatedBy;
                client.ModifiedBy = string.IsNullOrEmpty(client.ModifiedBy) ? "System" : client.ModifiedBy;
                _context.Clients.Add(client);
            }
            else
            {
                // This is an update
                var existing = await _context.Clients.FirstOrDefaultAsync(x => x.Id == client.Id);
                if (existing == null)
                    return null;

                existing.ClientName = client.ClientName;
                existing.Description = client.Description;
                existing.Model = client.Model;
                existing.FilePath = client.FilePath;
                existing.WorkflowType = client.WorkflowType;
                existing.RetentionPeriod = client.RetentionPeriod;
                existing.ModifiedOn = DateTime.UtcNow;
                existing.ModifiedBy = string.IsNullOrEmpty(client.ModifiedBy) ? "System" : client.ModifiedBy;
            }

            await _context.SaveChangesAsync();
            return client;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var client = await _context.Clients.FirstOrDefaultAsync(x => x.Id == id);
            if (client == null)
                return false;

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
