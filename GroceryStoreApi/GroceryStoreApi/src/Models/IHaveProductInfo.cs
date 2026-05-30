namespace GroceryStoreApi.Models;

public interface IHaveProductInfo
{
    int StoreId { get; set; }
    int ProductId { get; set; }
    Product Product { get; set; }
    int? GroupId { get; set; }
    Group? Group { get; set; }
}
