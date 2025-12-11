namespace notAInventoryManager.Models.DTOs;

public class LocationDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int ItemCount { get; set; }
    public int TotalQuantity { get; set; }
}

public class CreateLocationDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class UpdateLocationDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
