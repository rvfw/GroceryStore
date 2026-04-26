namespace GroceryStoreApi.Models;

public class Grade : IHaveTitle
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
}
