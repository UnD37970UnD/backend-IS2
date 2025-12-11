using Microsoft.EntityFrameworkCore;
using notAInventoryManager.Data;
using notAInventoryManager.Models.DTOs;
using notAInventoryManager.Models.Entities;
using notAInventoryManager.Services.Interfaces;

namespace notAInventoryManager.Services;

public class ItemSupplierService : IItemSupplierService
{
    private readonly AppDbContext _context;

    public ItemSupplierService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ItemSupplierDto>> GetSuppliersForItemAsync(int itemId)
    {
        return await _context.ItemSuppliers
            .Where(isup => isup.ItemId == itemId)
            .Include(isup => isup.Supplier)
            .Select(isup => new ItemSupplierDto
            {
                SupplierId = isup.SupplierId,
                SupplierName = isup.Supplier.Name,
                SupplierEmail = isup.Supplier.Email,
                SupplierPhone = isup.Supplier.Phone,
                CreatedAt = isup.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<ItemSupplierDto?> AddSupplierToItemAsync(int itemId, AddItemSupplierDto dto)
    {
        // Check if item exists
        var itemExists = await _context.Items.AnyAsync(i => i.Id == itemId);
        if (!itemExists) return null;

        // Check if supplier exists
        var supplier = await _context.Suppliers.FindAsync(dto.SupplierId);
        if (supplier == null) return null;

        // Check if relationship already exists
        var exists = await _context.ItemSuppliers
            .AnyAsync(isup => isup.ItemId == itemId && isup.SupplierId == dto.SupplierId);
        if (exists) return null;

        var itemSupplier = new ItemSupplier
        {
            ItemId = itemId,
            SupplierId = dto.SupplierId,
            CreatedAt = DateTime.UtcNow
        };

        _context.ItemSuppliers.Add(itemSupplier);
        await _context.SaveChangesAsync();

        return new ItemSupplierDto
        {
            SupplierId = supplier.Id,
            SupplierName = supplier.Name,
            SupplierEmail = supplier.Email,
            SupplierPhone = supplier.Phone,
            CreatedAt = itemSupplier.CreatedAt
        };
    }

    public async Task<bool> RemoveSupplierFromItemAsync(int itemId, int supplierId)
    {
        var itemSupplier = await _context.ItemSuppliers
            .FirstOrDefaultAsync(isup => isup.ItemId == itemId && isup.SupplierId == supplierId);

        if (itemSupplier == null) return false;

        _context.ItemSuppliers.Remove(itemSupplier);
        await _context.SaveChangesAsync();
        return true;
    }
}
