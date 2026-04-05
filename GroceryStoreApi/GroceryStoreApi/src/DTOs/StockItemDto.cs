using GroceryStoreApi.Models;

namespace GroceryStoreApi.DTOs;

public class StockItemDto
{
    public int Id { get; set; }
    public ProductDto Product { get; set; }
    public decimal Cost { get; set; }
    public int Count { get; set; }
    public int? GroupId { get; set; }

    public StockItemDto()
    {
    }

    public StockItemDto(StockItem stockItem)
    {
        Id = stockItem.Id;
        Product = new ProductDto(stockItem.Product);
        Cost = stockItem.Cost;
        Count = stockItem.Count;
        GroupId = stockItem.GroupId;
    }

    public StockItemDto(int id, Product product, decimal cost, int count, int? groupId = null)
    {
        Id = id;
        Product = new ProductDto(product);
        Cost = cost;
        Count = count;
        GroupId = groupId;
    }
}

public class CreateStockItemDto
{
    public int ProductId { get; set; }
    public decimal Cost { get; set; }
    public int Count { get; set; }
    public int? GroupId { get; set; }

    public CreateStockItemDto()
    {
    }

    public CreateStockItemDto(int productId, decimal cost, int count, int? groupId = null)
    {
        ProductId = productId;
        Cost = cost;
        Count = count;
        GroupId = groupId;
    }
}

public class UpdateStockItemDto
{
    public decimal? Cost { get; set; }
    public int? GroupId { get; set; }
}