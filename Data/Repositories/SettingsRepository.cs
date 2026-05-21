using Services.Interfaces;
using Services.Entities;
using Data.Data;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public sealed class SettingsRepository : ISettingsRepository
{
    private readonly AppDbContext _db;

    public SettingsRepository(AppDbContext db) => _db = db;

    public async Task<string?> GetAsync(string key, CancellationToken ct = default)
    {
        return await _db.AppSettings
            .AsNoTracking()
            .Where(x => x.Key == key)
            .Select(x => x.Value)
            .FirstOrDefaultAsync(ct);
    }

    public async Task SetAsync(string key, string value, CancellationToken ct = default)
    {
        var entity = await _db.AppSettings.FirstOrDefaultAsync(x => x.Key == key, ct);
        if (entity is null)
        {
            _db.AppSettings.Add(new AppSetting { Key = key, Value = value });
        }
        else
        {
            entity.Value = value;
        }

        await _db.SaveChangesAsync(ct);
    }
}

