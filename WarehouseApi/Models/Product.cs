
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseApi.Models;

[Table("Products")]
public class Product
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";

    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public List<Delivery> Deliveries { get; set; } = new();

    public ProductDetails? Details { get; set; }
public List<Category> Categories { get; set; } = new();
}
