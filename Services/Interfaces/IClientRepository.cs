using Services.Entities;

namespace Services.Interfaces;

public interface IClientRepository
{
    Task<List<Client>> GetAllAsync(string? search = null, CancellationToken ct = default);
    Task<Client?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(Client client, CancellationToken ct = default);
    Task UpdateAsync(Client client, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

