using Microsoft.EntityFrameworkCore;
using notAInventoryManager.Data;
using notAInventoryManager.Models.DTOs;
using notAInventoryManager.Models.Entities;
using notAInventoryManager.Services.Interfaces;

namespace notAInventoryManager.Services;

public class LocationService : ILocationService
{
    private readonly AppDbContext _context;

    public LocationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<LocationDto>> GetAllAsync()
    {
        return await _context.Locations
            .Select(l => new LocationDto
            {
                Id = l.Id,
                Name = l.Name,
                Description = l.Description,
                CreatedAt = l.CreatedAt,
                UpdatedAt = l.UpdatedAt,
                ItemCount = l.ItemLocations.Count,
                TotalQuantity = l.ItemLocations.Sum(il => il.Quantity)
            })
            .ToListAsync();
    }

    public async Task<LocationDto?> GetByIdAsync(int id)
    {
        return await _context.Locations
            .Where(l => l.Id == id)
            .Select(l => new LocationDto
            {
                Id = l.Id,
                Name = l.Name,
                Description = l.Description,
                CreatedAt = l.CreatedAt,
                UpdatedAt = l.UpdatedAt,
                ItemCount = l.ItemLocations.Count,
                TotalQuantity = l.ItemLocations.Sum(il => il.Quantity)
            })
            .FirstOrDefaultAsync();
    }

    public async Task<LocationDto> CreateAsync(CreateLocationDto dto)
    {
        var location = new Location
        {
            Name = dto.Name,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Locations.Add(location);
        await _context.SaveChangesAsync();

        return new LocationDto
        {
            Id = location.Id,
            Name = location.Name,
            Description = location.Description,
            CreatedAt = location.CreatedAt,
            UpdatedAt = location.UpdatedAt,
            ItemCount = 0,
            TotalQuantity = 0
        };
    }

    public async Task<LocationDto?> UpdateAsync(int id, UpdateLocationDto dto)
    {
        var location = await _context.Locations.FindAsync(id);
        if (location == null) return null;

        location.Name = dto.Name;
        location.Description = dto.Description;
        location.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var stats = await _context.ItemLocations
            .Where(il => il.LocationId == id)
            .GroupBy(il => il.LocationId)
            .Select(g => new { ItemCount = g.Count(), TotalQuantity = g.Sum(il => il.Quantity) })
            .FirstOrDefaultAsync();

        return new LocationDto
        {
            Id = location.Id,
            Name = location.Name,
            Description = location.Description,
            CreatedAt = location.CreatedAt,
            UpdatedAt = location.UpdatedAt,
            ItemCount = stats?.ItemCount ?? 0,
            TotalQuantity = stats?.TotalQuantity ?? 0
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var location = await _context.Locations.FindAsync(id);
        if (location == null) return false;

        _context.Locations.Remove(location);
        await _context.SaveChangesAsync();
        return true;
    }
}
