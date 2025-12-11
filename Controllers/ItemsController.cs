using Microsoft.AspNetCore.Mvc;
using notAInventoryManager.Models.DTOs;
using notAInventoryManager.Services.Interfaces;

namespace notAInventoryManager.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly IItemService _itemService;
    private readonly IItemSupplierService _itemSupplierService;
    private readonly IItemLocationService _itemLocationService;

    public ItemsController(
        IItemService itemService,
        IItemSupplierService itemSupplierService,
        IItemLocationService itemLocationService)
    {
        _itemService = itemService;
        _itemSupplierService = itemSupplierService;
        _itemLocationService = itemLocationService;
    }

    // ==================== Item CRUD ====================

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ItemListDto>>> GetAll()
    {
        var items = await _itemService.GetAllAsync();
        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ItemDto>> GetById(int id)
    {
        var item = await _itemService.GetByIdAsync(id);
        if (item == null)
            return NotFound();

        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<ItemDto>> Create(CreateItemDto dto)
    {
        var item = await _itemService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ItemDto>> Update(int id, UpdateItemDto dto)
    {
        var item = await _itemService.UpdateAsync(id, dto);
        if (item == null)
            return NotFound();

        return Ok(item);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _itemService.DeleteAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }

    // ==================== Item-Supplier Relations ====================

    [HttpGet("{id}/suppliers")]
    public async Task<ActionResult<IEnumerable<ItemSupplierDto>>> GetSuppliers(int id)
    {
        var item = await _itemService.GetByIdAsync(id);
        if (item == null)
            return NotFound();

        var suppliers = await _itemSupplierService.GetSuppliersForItemAsync(id);
        return Ok(suppliers);
    }

    [HttpPost("{id}/suppliers")]
    public async Task<ActionResult<ItemSupplierDto>> AddSupplier(int id, AddItemSupplierDto dto)
    {
        var result = await _itemSupplierService.AddSupplierToItemAsync(id, dto);
        if (result == null)
            return BadRequest("Item or supplier not found, or relationship already exists.");

        return Created($"api/items/{id}/suppliers/{dto.SupplierId}", result);
    }

    [HttpDelete("{id}/suppliers/{supplierId}")]
    public async Task<ActionResult> RemoveSupplier(int id, int supplierId)
    {
        var result = await _itemSupplierService.RemoveSupplierFromItemAsync(id, supplierId);
        if (!result)
            return NotFound();

        return NoContent();
    }

    // ==================== Item-Location Relations ====================

    [HttpGet("{id}/locations")]
    public async Task<ActionResult<IEnumerable<ItemLocationDto>>> GetLocations(int id)
    {
        var item = await _itemService.GetByIdAsync(id);
        if (item == null)
            return NotFound();

        var locations = await _itemLocationService.GetLocationsForItemAsync(id);
        return Ok(locations);
    }

    [HttpPost("{id}/locations")]
    public async Task<ActionResult<ItemLocationDto>> AddToLocation(int id, AddItemLocationDto dto)
    {
        var result = await _itemLocationService.AddItemToLocationAsync(id, dto);
        if (result == null)
            return BadRequest("Item or location not found.");

        return Created($"api/items/{id}/locations/{dto.LocationId}", result);
    }

    [HttpPut("{id}/locations/{locationId}")]
    public async Task<ActionResult<ItemLocationDto>> UpdateQuantityAtLocation(int id, int locationId, UpdateItemLocationDto dto)
    {
        var result = await _itemLocationService.UpdateItemQuantityAtLocationAsync(id, locationId, dto);
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpDelete("{id}/locations/{locationId}")]
    public async Task<ActionResult> RemoveFromLocation(int id, int locationId)
    {
        var result = await _itemLocationService.RemoveItemFromLocationAsync(id, locationId);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
