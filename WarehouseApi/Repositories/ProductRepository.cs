
using Microsoft.EntityFrameworkCore;
using WarehouseApi.Data;
using WarehouseApi.Models;

namespace WarehouseApi.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly WarehouseContext _context;

    public ProductRepository(WarehouseContext context)
    {
        _context = context;
    }


public async Task<List<Product>> GetAllAsync(
    string? search,
    string? sortBy,
    bool descending,
    int page,
    int pageSize)
{
    var query = _context.Products
        .Include(p => p.Supplier)
        .AsQueryable();

    // Фильтрация по названию
    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(p => p.Name.Contains(search));
    }

    // Сортировка
    query = sortBy?.ToLower() switch
    {
        "name" => descending
            ? query.OrderByDescending(p => p.Name)
            : query.OrderBy(p => p.Name),

      "price" => descending
    ? query.OrderByDescending(p => (double)p.Price)
    : query.OrderBy(p => (double)p.Price),

        "quantity" => descending
            ? query.OrderByDescending(p => p.Quantity)
            : query.OrderBy(p => p.Quantity),

        _ => descending
            ? query.OrderByDescending(p => p.Id)
            : query.OrderBy(p => p.Id)
    };

    // Пагинация
    return await query
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();
}


    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public async Task DeleteAsync(Product product)
    {
        _context.Products.Remove(product);
        await Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
