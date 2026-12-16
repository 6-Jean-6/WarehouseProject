
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace WarehouseTests.Integration;

public class ApiTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;

    private const string TestJwtKey =
        "Test-Only-JWT-Key-123456789012345678901234";

    public ApiTests(WebApplicationFactory<Program> factory)
    {
        Environment.SetEnvironmentVariable("Jwt__Key", TestJwtKey);

        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task ProductsEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
        Environment.SetEnvironmentVariable("Jwt__Key", null);
    }
}
