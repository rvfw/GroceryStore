namespace GroceryStoreApi.DTOs;

public class StoreReportDto
{
    public int StoreId { get; init; }
    public DateOnly From { get; init; }
    public DateOnly To { get; init; }
    public int? ProductId { get; init; }
    public int? DepartmentId { get; init; }
    public int? CategoryId { get; init; }
    public int? ProducerId { get; init; }
    public int CurrentStockQuantity { get; init; }
    public decimal CurrentStockCost { get; init; }
    public StoreStatisticsDto Statistics { get; init; } = new();
    public List<DailySaleDto> Sales { get; init; } = [];
    public List<DailyLossDto> Losses { get; init; } = [];
    public List<DailyReceiptDto> Receipts { get; init; } = [];
}

public class StoreStatisticsDto
{
    public int SoldQuantity { get; init; }
    public decimal SalesRevenue { get; init; }
    public decimal SalesCost { get; init; }
    public decimal SalesProfit { get; init; }
    public int LostQuantity { get; init; }
    public decimal LossCost { get; init; }
    public int ReceiptQuantity { get; init; }
    public decimal ReceiptsCost { get; init; }
}