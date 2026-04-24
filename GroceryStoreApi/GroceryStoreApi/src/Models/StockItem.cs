namespace GroceryStoreApi.Models;

public class StockItem : IHaveProductInfo
{
    public int Id { get; set; }
    public int StoreId { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int? GroupId { get; set; }
    public Group? Group { get; set; }
    public decimal Cost { get; set; }
    public int Count { get; set; }

    public StockItem() { }

    public StockItem(int storeId, int productId, decimal cost, int count, int? groupId = null)
    {
        StoreId = storeId;
        ProductId = productId;
        Cost = cost;
        Count = count;
        GroupId = groupId;
    }
}
