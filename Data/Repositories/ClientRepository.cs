using Services.Interfaces;
using Services.Entities;
using Data.Data;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public sealed class ClientRepository : IClientRepository
{
    private readonly AppDbContext _db;

    public ClientRepository(AppDbContext db) => _db = db;

    public async Task<List<Client>> GetAllAsync(string? search = null, CancellationToken ct = default)
    {
        var q = _db.Clients.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            q = q.Where(x =>
                x.Name.Contains(search) ||
                x.TaxId.Contains(search) ||
                x.Phone.Contains(search) ||
                x.Email.Contains(search));
        }

        return await q.OrderBy(x => x.Name).ToListAsync(ct);
    }

    public Task<Client?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _db.Clients.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Client client, CancellationToken ct = default)
    {
        _db.Clients.Add(client);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Client client, CancellationToken ct = default)
    {
        _db.Clients.Update(client);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await _db.Clients.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return;
        _db.Clients.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }
}

