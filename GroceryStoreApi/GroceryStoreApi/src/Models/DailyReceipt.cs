namespace GroceryStoreApi.Models;

public class DailyReceipt
{
    public int Id { get; set; }
    public int StoreId { get; set; }

    public int StockItemId { get; set; }
    public StockItem StockItem { get; set; } = null!;

    public DateOnly Date { get; set; }
    public int Quantity { get; set; }
    public decimal Cost { get; set; }
}
