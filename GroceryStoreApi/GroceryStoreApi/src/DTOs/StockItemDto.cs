using System.ComponentModel.DataAnnotations;
using GroceryStoreApi.Models;

namespace GroceryStoreApi.DTOs;

public class StockItemDto
{
    public int Id { get; set; }
    public int StoreId { get; set; }
    public ProductDto Product { get; set; }
    public decimal Cost { get; set; }
    public int Count { get; set; }
    public int? GroupId { get; set; }
    public string? GroupTitle { get; set; }

    public StockItemDto(StockItem stockItem)
    {
        Id = stockItem.Id;
        StoreId = stockItem.StoreId;
        Product = new ProductDto(stockItem.Product);
        Cost = stockItem.Cost;
        Count = stockItem.Count;
        GroupId = stockItem.GroupId;
        GroupTitle = stockItem.Group?.Title;
    }

    public StockItemDto(int id, int storeId, Product product, decimal cost, int count, int? groupId = null, string? groupTitle = null)
    {
        Id = id;
        StoreId = storeId;
        Product = new ProductDto(product);
        Cost = cost;
        Count = count;
        GroupId = groupId;
        GroupTitle = groupTitle;
    }
}

public class CreateStockItemRequest
{
    public int ProductId { get; set; }
    [Range(0, 1e12)]
    public decimal Cost { get; set; }
    [Range(0, 1e12)]
    public int Count { get; set; }
    public int? GroupId { get; set; }

    public CreateStockItemRequest(int productId, decimal cost, int count, int? groupId = null)
    {
        ProductId = productId;
        Cost = cost;
        Count = count;
        GroupId = groupId;
    }
}

public class UpdateStockItemDto
{
    [Range(0, 1e12)]
    public decimal? Cost { get; set; }
    public int? GroupId { get; set; }
}