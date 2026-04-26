namespace GroceryStoreApi.Models;

public class Group : IHaveTitle
{
    public int Id { get; set; }
    public int StoreId { get; set; }
    public string Title { get; set; } = String.Empty;

    public Group() { }

    public Group(int storeId, string title)
    {
        StoreId = storeId;
        Title = title;
    }
}
