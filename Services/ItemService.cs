using Microsoft.EntityFrameworkCore;
using notAInventoryManager.Data;
using notAInventoryManager.Models.DTOs;
using notAInventoryManager.Models.Entities;
using notAInventoryManager.Services.Interfaces;

namespace notAInventoryManager.Services;

public class ItemService : IItemService
{
    private readonly AppDbContext _context;

    public ItemService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ItemListDto>> GetAllAsync()
    {
        return await _context.Items
            .Include(i => i.Category)
            .Include(i => i.ItemSuppliers)
            .Include(i => i.ItemLocations)
            .Select(i => new ItemListDto
            {
                Id = i.Id,
                Name = i.Name,
                Description = i.Description,
                Price = i.Price,
                Sku = i.Sku,
                MinStockLevel = i.MinStockLevel,
                CategoryName = i.Category != null ? i.Category.Name : null,
                TotalQuantity = i.ItemLocations.Sum(il => il.Quantity),
                SupplierCount = i.ItemSuppliers.Count,
                LocationCount = i.ItemLocations.Count
            })
            .ToListAsync();
    }

    public async Task<ItemDto?> GetByIdAsync(int id)
    {
        var item = await _context.Items
            .Include(i => i.Category)
            .Include(i => i.ItemSuppliers)
                .ThenInclude(isup => isup.Supplier)
            .Include(i => i.ItemLocations)
                .ThenInclude(iloc => iloc.Location)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item == null) return null;

        return new ItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Description = item.Description,
            Price = item.Price,
            Sku = item.Sku,
            MinStockLevel = item.MinStockLevel,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            CategoryId = item.CategoryId,
            CategoryName = item.Category?.Name,
            TotalQuantity = item.ItemLocations.Sum(il => il.Quantity),
            Suppliers = item.ItemSuppliers.Select(isup => new ItemSupplierDto
            {
                SupplierId = isup.SupplierId,
                SupplierName = isup.Supplier.Name,
                SupplierEmail = isup.Supplier.Email,
                SupplierPhone = isup.Supplier.Phone,
                CreatedAt = isup.CreatedAt
            }).ToList(),
            Locations = item.ItemLocations.Select(iloc => new ItemLocationDto
            {
                LocationId = iloc.LocationId,
                LocationName = iloc.Location.Name,
                Quantity = iloc.Quantity,
                CreatedAt = iloc.CreatedAt,
                UpdatedAt = iloc.UpdatedAt
            }).ToList()
        };
    }

    public async Task<ItemDto> CreateAsync(CreateItemDto dto)
    {
        var item = new Item
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Sku = dto.Sku,
            MinStockLevel = dto.MinStockLevel,
            CategoryId = dto.CategoryId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Items.Add(item);
        await _context.SaveChangesAsync();

        // Reload with category
        await _context.Entry(item).Reference(i => i.Category).LoadAsync();

        return new ItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Description = item.Description,
            Price = item.Price,
            Sku = item.Sku,
            MinStockLevel = item.MinStockLevel,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            CategoryId = item.CategoryId,
            CategoryName = item.Category?.Name,
            TotalQuantity = 0,
            Suppliers = new List<ItemSupplierDto>(),
            Locations = new List<ItemLocationDto>()
        };
    }

    public async Task<ItemDto?> UpdateAsync(int id, UpdateItemDto dto)
    {
        var item = await _context.Items
            .Include(i => i.Category)
            .Include(i => i.ItemSuppliers)
                .ThenInclude(isup => isup.Supplier)
            .Include(i => i.ItemLocations)
                .ThenInclude(iloc => iloc.Location)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item == null) return null;

        item.Name = dto.Name;
        item.Description = dto.Description;
        item.Price = dto.Price;
        item.Sku = dto.Sku;
        item.MinStockLevel = dto.MinStockLevel;
        item.CategoryId = dto.CategoryId;
        item.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Reload category if changed
        if (dto.CategoryId != null)
        {
            await _context.Entry(item).Reference(i => i.Category).LoadAsync();
        }

        return new ItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Description = item.Description,
            Price = item.Price,
            Sku = item.Sku,
            MinStockLevel = item.MinStockLevel,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            CategoryId = item.CategoryId,
            CategoryName = item.Category?.Name,
            TotalQuantity = item.ItemLocations.Sum(il => il.Quantity),
            Suppliers = item.ItemSuppliers.Select(isup => new ItemSupplierDto
            {
                SupplierId = isup.SupplierId,
                SupplierName = isup.Supplier.Name,
                SupplierEmail = isup.Supplier.Email,
                SupplierPhone = isup.Supplier.Phone,
                CreatedAt = isup.CreatedAt
            }).ToList(),
            Locations = item.ItemLocations.Select(iloc => new ItemLocationDto
            {
                LocationId = iloc.LocationId,
                LocationName = iloc.Location.Name,
                Quantity = iloc.Quantity,
                CreatedAt = iloc.CreatedAt,
                UpdatedAt = iloc.UpdatedAt
            }).ToList()
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _context.Items.FindAsync(id);
        if (item == null) return false;

        _context.Items.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }
}
