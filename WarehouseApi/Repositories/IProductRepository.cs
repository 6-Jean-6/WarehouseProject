
using WarehouseApi.Models;

namespace WarehouseApi.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(
        string? search,
        string? sortBy,
        bool descending,
        int page,
        int pageSize);

    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
    Task DeleteAsync(Product product);
    Task SaveChangesAsync();
}
