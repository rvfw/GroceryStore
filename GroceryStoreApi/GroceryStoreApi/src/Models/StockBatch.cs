namespace GroceryStoreApi.Models;

public class StockBatch : IHaveProductInfo
{
    public int Id { get; set; }
    public int StoreId { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int? GroupId { get; set; }
    public Group? Group { get; set; }
    public DateOnly ReceivedDate { get; set; }
    public DateOnly? ExpiresOn { get; set; }
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
}
