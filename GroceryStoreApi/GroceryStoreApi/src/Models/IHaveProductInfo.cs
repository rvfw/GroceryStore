namespace GroceryStoreApi.Models;

public interface IHaveProductInfo
{
    int ProductId { get; set; }
    Product Product { get; set; }
}