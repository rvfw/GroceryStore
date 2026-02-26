namespace GroceryStoreApi.Models;

public class Store
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Inn { get; set; } = string.Empty;
    public string? Phone { get; set; }
}
