namespace notAInventoryManager.Models.Entities;

public class ItemLocation
{
    public int ItemId { get; set; }
    public int LocationId { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Item Item { get; set; } = null!;
    public Location Location { get; set; } = null!;
}
