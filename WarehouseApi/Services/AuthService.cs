using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using WarehouseApi.DTOs;
using WarehouseApi.Settings;

namespace WarehouseApi.Services;

public class AuthService
{
    private readonly JwtSettings _settings;
    private readonly IConfiguration _configuration;

    public AuthService(
        IOptions<JwtSettings> settings,
        IConfiguration configuration)
    {
        _settings = settings.Value;
        _configuration = configuration;
    }

    public string? Login(LoginDto dto)
    {
        string? username = null;
        string? role = null;

        var managerName = _configuration["DemoUsers:Manager:Username"];
        var managerPassword = _configuration["DemoUsers:Manager:Password"];

        var warehouseName = _configuration["DemoUsers:Warehouseman:Username"];
        var warehousePassword = _configuration["DemoUsers:Warehouseman:Password"];

        if (dto.Username == managerName &&
            dto.Password == managerPassword)
        {
            username = managerName;
            role = "Менеджер";
        }
        else if (dto.Username == warehouseName &&
                 dto.Password == warehousePassword)
        {
            username = warehouseName;
            role = "Кладовщик";
        }

        if (username == null || role == null)
            return null;

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_settings.Key));

        var credentials = new SigningCredentials(
            key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                _settings.ExpirationMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}