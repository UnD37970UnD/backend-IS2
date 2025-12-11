namespace notAInventoryManager.Models.Entities;

public class Item
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? Sku { get; set; }
    public int MinStockLevel { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Foreign key
    public int? CategoryId { get; set; }

    // Navigation properties
    public Category? Category { get; set; }
    public ICollection<ItemSupplier> ItemSuppliers { get; set; } = new List<ItemSupplier>();
    public ICollection<ItemLocation> ItemLocations { get; set; } = new List<ItemLocation>();
}
