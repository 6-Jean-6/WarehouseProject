
using System.ComponentModel.DataAnnotations;

namespace WarehouseApi.DTOs;

public class CreateProductDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = "";

    [Range(0.01, 100000000)]
    public decimal Price { get; set; }

    [Range(0, 1000000)]
    public int Quantity { get; set; }

    [Range(1, int.MaxValue)]
    public int SupplierId { get; set; }
}
