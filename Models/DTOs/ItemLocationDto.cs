namespace notAInventoryManager.Models.DTOs;

public class ItemLocationDto
{
    public int LocationId { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class AddItemLocationDto
{
    public int LocationId { get; set; }
    public int Quantity { get; set; }
}

public class UpdateItemLocationDto
{
    public int Quantity { get; set; }
}
