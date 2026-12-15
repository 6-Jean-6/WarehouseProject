
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using WarehouseApi.DTOs;
using WarehouseApi.Models;
using WarehouseApi.Repositories;
using WarehouseApi.Services;

namespace WarehouseTests.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repository = new();
    private readonly Mock<ILogger<ProductService>> _logger = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _service = new ProductService(
            _repository.Object,
            _logger.Object);
    }

    // 1. Получение списка товаров
    [Fact]
    public async Task GetAllAsync_ReturnsProducts()
    {
        var products = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "Ноутбук",
                Price = 75400,
                Quantity = 21,
                Supplier = new Supplier { Name = "Поставщик №1" }
            }
        };

        _repository
            .Setup(r => r.GetAllAsync(null, null, false, 1, 10))
            .ReturnsAsync(products);

        var result = await _service.GetAllAsync(null, null, false, 1, 10);

        Assert.Single(result);
        Assert.Equal("Ноутбук", result[0].Name);
        Assert.Equal("Поставщик №1", result[0].SupplierName);
    }

    // 2. Получение товара по ID
    [Fact]
    public async Task GetByIdAsync_ReturnsProduct()
    {
        var product = new Product
        {
            Id = 5,
            Name = "Мышь",
            Price = 1500,
            Quantity = 30
        };

        _repository
            .Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync(product);

        var result = await _service.GetByIdAsync(5);

        Assert.NotNull(result);
        Assert.Equal("Мышь", result.Name);
        Assert.Equal(1500, result.Price);
    }

    // 3. Создание товара
    [Fact]
    public async Task CreateAsync_CreatesProduct()
    {
        var product = new Product
        {
            Id = 10,
            Name = "Клавиатура",
            Price = 3500,
            Quantity = 15
        };

        _repository
            .Setup(r => r.AddAsync(It.IsAny<Product>()))
            .Callback<Product>(p => p.Id = 10)
            .Returns(Task.CompletedTask);

        _repository
            .Setup(r => r.GetByIdAsync(10))
            .ReturnsAsync(product);

        _repository
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(
            new CreateProductDto
            {
                Name = "Клавиатура",
                Price = 3500,
                Quantity = 15,
                SupplierId = 1
            });

        Assert.NotNull(result);
        Assert.Equal("Клавиатура", result.Name);

        _repository.Verify(
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Once);
    }

    // 4. Обновление товара
    [Fact]
    public async Task UpdateAsync_UpdatesProduct()
    {
        var product = new Product
        {
            Id = 1,
            Name = "Старая мышь",
            Price = 100,
            Quantity = 5
        };

        _repository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        _repository
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _service.UpdateAsync(
            1,
            new UpdateProductDto
            {
                Name = "Новая мышь",
                Price = 200,
                Quantity = 10
            });

        Assert.True(result);
        Assert.Equal("Новая мышь", product.Name);
        Assert.Equal(200, product.Price);
        Assert.Equal(10, product.Quantity);
    }

    // 5. Удаление товара
    [Fact]
    public async Task DeleteAsync_DeletesProduct()
    {
        var product = new Product
        {
            Id = 1,
            Name = "Тестовый товар"
        };

        _repository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        _repository
            .Setup(r => r.DeleteAsync(product))
            .Returns(Task.CompletedTask);

        _repository
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _service.DeleteAsync(1);

        Assert.True(result);

        _repository.Verify(
            r => r.DeleteAsync(product),
            Times.Once);
    }
}
