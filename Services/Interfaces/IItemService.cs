using notAInventoryManager.Models.DTOs;

namespace notAInventoryManager.Services.Interfaces;

public interface IItemService
{
    Task<IEnumerable<ItemListDto>> GetAllAsync();
    Task<ItemDto?> GetByIdAsync(int id);
    Task<ItemDto> CreateAsync(CreateItemDto dto);
    Task<ItemDto?> UpdateAsync(int id, UpdateItemDto dto);
    Task<bool> DeleteAsync(int id);
}
