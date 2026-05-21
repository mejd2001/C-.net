using Services.Interfaces;
using Services.Entities;
using Services.Enums;
using Data.Data;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public sealed class InvoiceRepository : IInvoiceRepository
{
    private readonly AppDbContext _db;

    public InvoiceRepository(AppDbContext db) => _db = db;

    public async Task<List<Invoice>> GetAllAsync(
        DateTime? from = null,
        DateTime? to = null,
        string? search = null,
        InvoiceStatus? status = null,
        CancellationToken ct = default)
    {
        var q = _db.Invoices
            .AsNoTracking()
            .Include(x => x.Client)
            .Include(x => x.Lines).ThenInclude(l => l.Product)
            .AsQueryable();

        if (from is not null) q = q.Where(x => x.Date >= from.Value.Date);
        if (to is not null) q = q.Where(x => x.Date <= to.Value.Date);
        if (status is not null) q = q.Where(x => x.Status == status);
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            q = q.Where(x =>
                x.Number.Contains(search) ||
                (x.Client != null && x.Client.Name.Contains(search)));
        }

        return await q.OrderByDescending(x => x.Date).ThenByDescending(x => x.Id).ToListAsync(ct);
    }

    public Task<Invoice?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _db.Invoices
            .Include(x => x.Client)
            .Include(x => x.Lines).ThenInclude(l => l.Product)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<string> GetNextInvoiceNumberAsync(DateTime forDate, CancellationToken ct = default)
    {
        var year = forDate.Year;
        var prefix = $"{year}-";

        var last = await _db.Invoices
            .AsNoTracking()
            .Where(i => i.Number.StartsWith(prefix))
            .OrderByDescending(i => i.Number)
            .Select(i => i.Number)
            .FirstOrDefaultAsync(ct);

        int nextSeq = 1;
        if (!string.IsNullOrWhiteSpace(last))
        {
            var parts = last.Split('-', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2 && int.TryParse(parts[1], out var seq))
                nextSeq = seq + 1;
        }

        return $"{year}-{nextSeq:0000}";
    }

    public async Task AddAsync(Invoice invoice, CancellationToken ct = default)
    {
        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Invoice invoice, CancellationToken ct = default)
    {
        var existing = await _db.Invoices
            .Include(i => i.Lines)
            .FirstOrDefaultAsync(i => i.Id == invoice.Id, ct);
        if (existing is null) return;

        existing.Number = invoice.Number;
        existing.Date = invoice.Date;
        existing.ClientId = invoice.ClientId;
        existing.TimbreFiscal = invoice.TimbreFiscal;
        existing.Status = invoice.Status;

        _db.InvoiceLines.RemoveRange(existing.Lines);
        foreach (var line in invoice.Lines)
        {
            line.InvoiceId = existing.Id;
            line.Id = 0;
            _db.InvoiceLines.Add(line);
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await _db.Invoices
            .Include(i => i.Lines)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return;
        _db.Invoices.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }
}
