namespace notAInventoryManager.Models.DTOs;

public class ItemSupplierDto
{
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string? SupplierEmail { get; set; }
    public string? SupplierPhone { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AddItemSupplierDto
{
    public int SupplierId { get; set; }
}
