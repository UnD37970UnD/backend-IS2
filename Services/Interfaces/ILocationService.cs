using notAInventoryManager.Models.DTOs;

namespace notAInventoryManager.Services.Interfaces;

public interface ILocationService
{
    Task<IEnumerable<LocationDto>> GetAllAsync();
    Task<LocationDto?> GetByIdAsync(int id);
    Task<LocationDto> CreateAsync(CreateLocationDto dto);
    Task<LocationDto?> UpdateAsync(int id, UpdateLocationDto dto);
    Task<bool> DeleteAsync(int id);
}
