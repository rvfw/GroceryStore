using System.Text.Json.Serialization;

namespace GroceryStoreApi.Models;

public class Category
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
}
