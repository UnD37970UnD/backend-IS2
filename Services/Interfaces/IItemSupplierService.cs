using notAInventoryManager.Models.DTOs;

namespace notAInventoryManager.Services.Interfaces;

public interface IItemSupplierService
{
    Task<IEnumerable<ItemSupplierDto>> GetSuppliersForItemAsync(int itemId);
    Task<ItemSupplierDto?> AddSupplierToItemAsync(int itemId, AddItemSupplierDto dto);
    Task<bool> RemoveSupplierFromItemAsync(int itemId, int supplierId);
}
