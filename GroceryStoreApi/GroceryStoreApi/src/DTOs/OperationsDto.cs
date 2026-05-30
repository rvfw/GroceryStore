using System.ComponentModel.DataAnnotations;
using GroceryStoreApi.Models;

namespace GroceryStoreApi.DTOs;

public class DailySaleDto
{
    public int Id { get; init; }
    public int StoreId { get; init; }
    public int GroupId { get; init; }
    public ProductDto Product { get; init; }
    public DateOnly Date { get; init; }
    public int Quantity { get; init; }
    public decimal UnitCost { get; init; }
    public decimal UnitPrice { get; init; }

    public DailySaleDto(DailySale sale)
    {
        Id = sale.Id;
        StoreId = sale.StoreId;
        GroupId = sale.GroupId ?? 0;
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
    public int GroupId { get; init; }
    public ProductDto Product { get; init; }
    public DateOnly Date { get; init; }
    public int Quantity { get; init; }
    public decimal UnitCost { get; init; }

    public DailyLossDto(DailyLoss loss)
    {
        Id = loss.Id;
        StoreId = loss.StoreId;
        GroupId = loss.GroupId ?? 0;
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
    public int GroupId { get; init; }
    public ProductDto Product { get; init; }
    public DateOnly Date { get; init; }
    public int Quantity { get; init; }
    public decimal Cost { get; init; }

    public DailyReceiptDto(DailyReceipt receipt)
    {
        Id = receipt.Id;
        StoreId = receipt.StoreId;
        GroupId = receipt.GroupId ?? 0;
        Product = new ProductDto(receipt.Product);
        Date = receipt.Date;
        Quantity = receipt.Quantity;
        Cost = receipt.Cost;
    }
}

public class AutomaticOrderDto
{
    public int StoreId { get; init; }
    public ProductDto Product { get; init; }
    public int? GroupId { get; init; }
    public string? GroupTitle { get; init; }
    public int CurrentQuantity { get; init; }
    public int TargetQuantity { get; init; }
    public int SuggestedQuantity { get; init; }
    public decimal AverageDailySales { get; init; }
    public int? ShelfLifeDays { get; init; }
    public int UnitVolumeMl { get; init; }
    public int PlannedVolumeMl { get; init; }

    public AutomaticOrderDto(int storeId, Product product, int? groupId, string? groupTitle)
    {
        StoreId = storeId;
        Product = new ProductDto(product);
        GroupId = groupId;
        GroupTitle = groupTitle;
        ShelfLifeDays = product.ShelfLifeDays;
        UnitVolumeMl = product.VolumeMl ?? product.WeightG ?? 1;
    }
}

public class CreateDailySaleRequest
{
    public int ProductId { get; init; }
    public int GroupId { get; init; }
    public DateOnly Date { get; init; }
    [Range(1, 1e12)]
    public int Quantity { get; init; }
    [Range(0, 1e12)]
    public decimal UnitPrice { get; init; }
}

public class CreateDailyLossRequest
{
    public int ProductId { get; init; }
    public int GroupId { get; init; }
    public DateOnly Date { get; init; }
    [Range(1, 1e12)]
    public int Quantity { get; init; }
}

public class CreateDailyReceiptRequest
{
    public int ProductId { get; init; }
    public int GroupId { get; init; }
    public DateOnly Date { get; init; }
    [Range(1, 1e12)]
    public int Quantity { get; init; }
    [Range(0, 1e12)]
    public decimal Cost { get; init; }
}
