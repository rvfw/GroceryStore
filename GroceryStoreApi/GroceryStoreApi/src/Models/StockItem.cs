namespace GroceryStoreApi.Models;

public class StockItem
{
    public int Id { get; set; }

    public int StoreId { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public decimal Cost { get; set; }
    public int Count { get; set; }
}
