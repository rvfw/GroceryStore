namespace GroceryStoreApi.Models;

public class Producer : IHaveTitle
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
}
