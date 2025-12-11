using notAInventoryManager.Models.DTOs;

namespace notAInventoryManager.Services.Interfaces;

public interface IItemLocationService
{
    Task<IEnumerable<ItemLocationDto>> GetLocationsForItemAsync(int itemId);
    Task<ItemLocationDto?> AddItemToLocationAsync(int itemId, AddItemLocationDto dto);
    Task<ItemLocationDto?> UpdateItemQuantityAtLocationAsync(int itemId, int locationId, UpdateItemLocationDto dto);
    Task<bool> RemoveItemFromLocationAsync(int itemId, int locationId);
}
