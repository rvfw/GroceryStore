namespace GroceryStoreApi.Models;

public class DailySale
{
    public int Id { get; set; }
    public int StoreId { get; set; }

    public int StockItemId { get; set; }
    public StockItem StockItem { get; set; } = null!;

    public DateOnly Date { get; set; }
    public int Quantity { get; set; }
    public decimal Income { get; set; }
}
