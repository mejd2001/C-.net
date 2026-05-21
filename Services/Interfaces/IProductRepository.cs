using Services.Entities;

namespace Services.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(string? search = null, CancellationToken ct = default);
    Task<Product?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(Product product, CancellationToken ct = default);
    Task UpdateAsync(Product product, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

