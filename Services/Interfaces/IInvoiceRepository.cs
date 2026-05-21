using Services.Entities;
using Services.Enums;

namespace Services.Interfaces;

public interface IInvoiceRepository
{
    Task<List<Invoice>> GetAllAsync(
        DateTime? from = null,
        DateTime? to = null,
        string? search = null,
        InvoiceStatus? status = null,
        CancellationToken ct = default);
    Task<Invoice?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<string> GetNextInvoiceNumberAsync(DateTime forDate, CancellationToken ct = default);
    Task AddAsync(Invoice invoice, CancellationToken ct = default);
    Task UpdateAsync(Invoice invoice, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

