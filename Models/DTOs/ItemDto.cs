namespace notAInventoryManager.Models.DTOs;

public class ItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? Sku { get; set; }
    public int MinStockLevel { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public int TotalQuantity { get; set; }
    public List<ItemSupplierDto> Suppliers { get; set; } = new();
    public List<ItemLocationDto> Locations { get; set; } = new();
}

public class ItemListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? Sku { get; set; }
    public int MinStockLevel { get; set; }
    public string? CategoryName { get; set; }
    public int TotalQuantity { get; set; }
    public int SupplierCount { get; set; }
    public int LocationCount { get; set; }
}

public class CreateItemDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? Sku { get; set; }
    public int MinStockLevel { get; set; }
    public int? CategoryId { get; set; }
}

public class UpdateItemDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? Sku { get; set; }
    public int MinStockLevel { get; set; }
    public int? CategoryId { get; set; }
}
