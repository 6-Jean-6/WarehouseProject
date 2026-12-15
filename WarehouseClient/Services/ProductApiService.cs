
using System.Net.Http.Json;
using System.Net.Http.Headers;

namespace WarehouseClient.Services;

public class ProductApiService
{
    private readonly HttpClient _http;
    private readonly AuthApiService _auth;

    public ProductApiService(IHttpClientFactory factory, AuthApiService auth)
    {
        _http = factory.CreateClient("WarehouseApi");
        _auth = auth;
    }

    private void SetToken()
    {
        _http.DefaultRequestHeaders.Authorization =
            string.IsNullOrEmpty(_auth.Token)
            ? null
            : new AuthenticationHeaderValue("Bearer", _auth.Token);
    }

    public async Task<List<ProductDto>> GetAllAsync()
    {
        SetToken();
        return await _http.GetFromJsonAsync<List<ProductDto>>(
            "api/products?page=1&pageSize=100") ?? new();
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        SetToken();
        return await _http.GetFromJsonAsync<ProductDto>($"api/products/{id}");
    }

    public async Task<bool> CreateAsync(CreateProductDto product)
    {
        SetToken();
        var response = await _http.PostAsJsonAsync("api/products", product);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto product)
    {
        SetToken();
        var response = await _http.PutAsJsonAsync($"api/products/{id}", product);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        SetToken();
        var response = await _http.DeleteAsync($"api/products/{id}");
        return response.IsSuccessStatusCode;
    }
}

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string SupplierName { get; set; } = "";
}

public class CreateProductDto
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int SupplierId { get; set; } = 1;
}

public class UpdateProductDto
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}
