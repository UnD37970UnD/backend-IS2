using Microsoft.EntityFrameworkCore;
using notAInventoryManager.Data;
using notAInventoryManager.Models.DTOs;
using notAInventoryManager.Models.Entities;
using notAInventoryManager.Services.Interfaces;

namespace notAInventoryManager.Services;

public class ItemLocationService : IItemLocationService
{
    private readonly AppDbContext _context;

    public ItemLocationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ItemLocationDto>> GetLocationsForItemAsync(int itemId)
    {
        return await _context.ItemLocations
            .Where(iloc => iloc.ItemId == itemId)
            .Include(iloc => iloc.Location)
            .Select(iloc => new ItemLocationDto
            {
                LocationId = iloc.LocationId,
                LocationName = iloc.Location.Name,
                Quantity = iloc.Quantity,
                CreatedAt = iloc.CreatedAt,
                UpdatedAt = iloc.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<ItemLocationDto?> AddItemToLocationAsync(int itemId, AddItemLocationDto dto)
    {
        // Check if item exists
        var itemExists = await _context.Items.AnyAsync(i => i.Id == itemId);
        if (!itemExists) return null;

        // Check if location exists
        var location = await _context.Locations.FindAsync(dto.LocationId);
        if (location == null) return null;

        // Check if relationship already exists
        var existing = await _context.ItemLocations
            .FirstOrDefaultAsync(iloc => iloc.ItemId == itemId && iloc.LocationId == dto.LocationId);

        if (existing != null)
        {
            // Update quantity instead
            existing.Quantity += dto.Quantity;
            existing.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return new ItemLocationDto
            {
                LocationId = location.Id,
                LocationName = location.Name,
                Quantity = existing.Quantity,
                CreatedAt = existing.CreatedAt,
                UpdatedAt = existing.UpdatedAt
            };
        }

        var itemLocation = new ItemLocation
        {
            ItemId = itemId,
            LocationId = dto.LocationId,
            Quantity = dto.Quantity,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.ItemLocations.Add(itemLocation);
        await _context.SaveChangesAsync();

        return new ItemLocationDto
        {
            LocationId = location.Id,
            LocationName = location.Name,
            Quantity = itemLocation.Quantity,
            CreatedAt = itemLocation.CreatedAt,
            UpdatedAt = itemLocation.UpdatedAt
        };
    }

    public async Task<ItemLocationDto?> UpdateItemQuantityAtLocationAsync(int itemId, int locationId, UpdateItemLocationDto dto)
    {
        var itemLocation = await _context.ItemLocations
            .Include(iloc => iloc.Location)
            .FirstOrDefaultAsync(iloc => iloc.ItemId == itemId && iloc.LocationId == locationId);

        if (itemLocation == null) return null;

        itemLocation.Quantity = dto.Quantity;
        itemLocation.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new ItemLocationDto
        {
            LocationId = itemLocation.LocationId,
            LocationName = itemLocation.Location.Name,
            Quantity = itemLocation.Quantity,
            CreatedAt = itemLocation.CreatedAt,
            UpdatedAt = itemLocation.UpdatedAt
        };
    }

    public async Task<bool> RemoveItemFromLocationAsync(int itemId, int locationId)
    {
        var itemLocation = await _context.ItemLocations
            .FirstOrDefaultAsync(iloc => iloc.ItemId == itemId && iloc.LocationId == locationId);

        if (itemLocation == null) return false;

        _context.ItemLocations.Remove(itemLocation);
        await _context.SaveChangesAsync();
        return true;
    }
}
