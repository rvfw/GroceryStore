using GroceryStoreApi.Models;

namespace GroceryStoreApi.DTOs;

public class StockItemStatisticsDto
{
    public int Id { get; set; }
    public int StoreId { get; set; }
    public decimal SumCost { get; set; }
    public decimal Income { get; set; }
    public int Count { get; set; }
    public int? GroupId { get; set; }
    public string? GroupTitle { get; set; }

    public StockItemStatisticsDto(){}
    
    public StockItemStatisticsDto(int productId, int storeId, int? groupId, string? groupTitle)
    {
        Id = productId;
        StoreId = storeId;
        GroupId = groupId;
        GroupTitle = groupTitle;
    }
}