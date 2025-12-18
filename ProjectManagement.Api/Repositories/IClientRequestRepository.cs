using metier;

namespace ProjectManagement.Api.Repositories;

public interface IClientRequestRepository
{
    Task<IEnumerable<ClientRequest>> GetByClientIdAsync(int clientId);
    Task<IEnumerable<ClientRequest>> GetPendingAsync();
    Task<ClientRequest?> GetByIdAsync(int id);
    Task AddAsync(ClientRequest req);
    Task UpdateAsync(ClientRequest req);
}
