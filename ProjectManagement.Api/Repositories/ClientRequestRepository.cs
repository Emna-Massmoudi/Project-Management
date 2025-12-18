using API.Data;
using metier;
using Microsoft.EntityFrameworkCore;

namespace ProjectManagement.Api.Repositories
{
    public class ClientRequestRepository : IClientRequestRepository
    {
        private readonly ApplicationContext _context;

        public ClientRequestRepository(ApplicationContext context)
        {
            _context = context;
        }

        // CLIENT — ses demandes
        public async Task<IEnumerable<ClientRequest>> GetByClientIdAsync(int clientId)
        {
            return await _context.ClientRequests
                .Include(r => r.Project)
                .Where(r => r.ClientId == clientId)
                .ToListAsync();
        }

        // ADMIN — demandes en attente
        public async Task<IEnumerable<ClientRequest>> GetPendingAsync()
        {
            return await _context.ClientRequests
                .Include(r => r.Client)
                .Include(r => r.Project)
                .Where(r => r.Status == "Pending")
                .ToListAsync();
        }


        public async Task<ClientRequest?> GetByIdAsync(int id)
        {
            return await _context.ClientRequests
                .Include(r => r.Client)
                .Include(r => r.Project)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task AddAsync(ClientRequest req)
        {
            await _context.ClientRequests.AddAsync(req);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ClientRequest req)
        {
            _context.ClientRequests.Update(req);
            await _context.SaveChangesAsync();
        }
    }
}
