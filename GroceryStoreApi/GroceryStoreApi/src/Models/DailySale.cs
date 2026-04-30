namespace GroceryStoreApi.Models;

public class DailySale : IHaveProductInfo
{
    public int Id { get; set; }
    public int StoreId { get; set; }
    
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int? GroupId { get; set; }
    public Group? Group { get; set; }

    public DateOnly Date { get; set; }
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal UnitPrice { get; set; }
}
