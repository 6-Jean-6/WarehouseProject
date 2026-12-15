
using WarehouseApi.DTOs;
using WarehouseApi.Models;
using WarehouseApi.Repositories;

namespace WarehouseApi.Services;

public class ProductService
{
    private readonly ILogger<ProductService> _logger;
private readonly IProductRepository _repository;
    public ProductService(
    IProductRepository repository,
    ILogger<ProductService> logger)
{
    _repository = repository;
    _logger = logger;
}

   
public async Task<List<ProductDto>> GetAllAsync(
    string? search,
    string? sortBy,
    bool descending,
    int page,
    int pageSize)
{
    page = Math.Max(1, page);
    pageSize = Math.Clamp(pageSize, 1, 100);

    var products = await _repository.GetAllAsync(
        search, sortBy, descending, page, pageSize);

    return products.Select(p => new ProductDto
    {
        Id = p.Id,
        Name = p.Name,
        Price = p.Price,
        Quantity = p.Quantity,
        SupplierName = p.Supplier?.Name ?? "Не указан"
    }).ToList();
}


    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var p = await _repository.GetByIdAsync(id);

        if (p == null)
            return null;

        return new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Quantity = p.Quantity,
            SupplierName = p.Supplier?.Name ?? "Не указан"
        };
    }

    public async Task<ProductDto?> CreateAsync(CreateProductDto dto)
    {
        _logger.LogInformation(
    "Создание нового товара: {ProductName}",
    dto.Name);
        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Quantity = dto.Quantity,
            SupplierId = dto.SupplierId
        };

        await _repository.AddAsync(product);
        await _repository.SaveChangesAsync();

        return await GetByIdAsync(product.Id);
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
    {
        _logger.LogInformation(
    "Обновление товара с ID: {ProductId}",
    id);
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return false;

        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Quantity = dto.Quantity;

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return false;

        await _repository.DeleteAsync(product);
        await _repository.SaveChangesAsync();

        return true;
    }
}
