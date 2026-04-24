using System.ComponentModel.DataAnnotations;
using GroceryStoreApi.Models;

namespace GroceryStoreApi.DTOs;

public class DailySaleDto
{
    public int Id { get; init; }
    public int StoreId { get; init; }
    public ProductDto Product { get; init; }
    public DateOnly Date { get; init; }
    public int Quantity { get; init; }
    public decimal UnitCost { get; init; }
    public decimal UnitPrice { get; init; }

    public DailySaleDto(DailySale sale)
    {
        Id = sale.Id;
        StoreId = sale.StoreId;
        Product = new ProductDto(sale.Product);
        Date = sale.Date;
        Quantity = sale.Quantity;
        UnitCost = sale.UnitCost;
        UnitPrice = sale.UnitPrice;
    }
}

public class DailyLossDto
{
    public int Id { get; init; }
    public int StoreId { get; init; }
    public ProductDto Product { get; init; }
    public DateOnly Date { get; init; }
    public int Quantity { get; init; }
    public decimal UnitCost { get; init; }

    public DailyLossDto(DailyLoss loss)
    {
        Id = loss.Id;
        StoreId = loss.StoreId;
        Product = new ProductDto(loss.Product);
        Date = loss.Date;
        Quantity = loss.Quantity;
        UnitCost = loss.UnitCost;
    }
}

public class DailyReceiptDto
{
    public int Id { get; init; }
    public int StoreId { get; init; }
    public ProductDto Product { get; init; }
    public DateOnly Date { get; init; }
    public int Quantity { get; init; }
    public decimal Cost { get; init; }

    public DailyReceiptDto(DailyReceipt receipt)
    {
        Id = receipt.Id;
        StoreId = receipt.StoreId;
        Product = new ProductDto(receipt.Product);
        Date = receipt.Date;
        Quantity = receipt.Quantity;
        Cost = receipt.Cost;
    }
}

public class CreateDailySaleRequest
{
    public int ProductId { get; init; }
    public DateOnly Date { get; init; }
    [Range(1, 1e12)]
    public int Quantity { get; init; }
    [Range(0, 1e12)]
    public decimal UnitPrice { get; init; }
}

public class CreateDailyLossRequest
{
    public int ProductId { get; init; }
    public DateOnly Date { get; init; }
    [Range(1, 1e12)]
    public int Quantity { get; init; }
}

public class CreateDailyReceiptRequest
{
    public int ProductId { get; init; }
    public DateOnly Date { get; init; }
    [Range(1, 1e12)]
    public int Quantity { get; init; }
    [Range(0, 1e12)]
    public decimal Cost { get; init; }
}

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
    public StoreStatisticsDto Statistics { get; init; }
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