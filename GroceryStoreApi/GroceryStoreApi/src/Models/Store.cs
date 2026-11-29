namespace GroceryStoreApi.Models;

public class Store : IHaveTitle
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Inn { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int? WarehouseVolumeMl { get; set; }
    public int? OwnerId { get; set; }
}
