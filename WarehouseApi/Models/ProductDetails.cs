
namespace WarehouseApi.Models;

public class ProductDetails
{
    public int Id { get; set; }
    public string Description { get; set; } = "";
    public string StorageLocation { get; set; } = "";

    public int ProductId { get; set; }
    public Product? Product { get; set; }
}
