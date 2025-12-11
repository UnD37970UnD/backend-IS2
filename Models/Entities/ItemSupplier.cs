namespace notAInventoryManager.Models.Entities;

public class ItemSupplier
{
    public int ItemId { get; set; }
    public int SupplierId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Item Item { get; set; } = null!;
    public Supplier Supplier { get; set; } = null!;
}
