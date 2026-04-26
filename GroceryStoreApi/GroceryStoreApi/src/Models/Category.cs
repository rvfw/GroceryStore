namespace GroceryStoreApi.Models;

public class Category : IHaveTitle
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
}
