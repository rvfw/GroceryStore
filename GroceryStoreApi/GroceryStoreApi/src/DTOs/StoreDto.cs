using System.ComponentModel.DataAnnotations;
using GroceryStoreApi.Models;

namespace GroceryStoreApi.DTOs;

public class StoreDto
{
    public int Id { get; init; }
    public string Title { get; init; }
    public string Address { get; init; }
    public string Inn { get; init; }
    public string? Phone { get; init; }
    public int? WarehouseVolumeMl { get; init; }

    public StoreDto(Store store)
    {
        Id = store.Id;
        Title = store.Title;
        Address = store.Address;
        Inn = store.Inn;
        Phone = store.Phone;
        WarehouseVolumeMl = store.WarehouseVolumeMl;
    }

    public StoreDto(int id, string title, string address, string inn, string? phone = null, int? warehouseVolumeMl = null)
    {
        Id = id;
        Title = title;
        Address = address;
        Inn = inn;
        Phone = phone;
        WarehouseVolumeMl = warehouseVolumeMl;
    }
}

public class CreateStoreRequest
{
    [MinLength(4), MaxLength(32)]
    public string Title { get; init; }
    [MinLength(8), MaxLength(128)]
    public string Address { get; init; }
    [MinLength(10), MaxLength(12)]
    public string Inn { get; init; }
    [MinLength(11), MaxLength(12)]
    public string? Phone { get; init; }
    [Range(0, 1e12)]
    public int? WarehouseVolumeMl { get; init; }

    public CreateStoreRequest(string title, string address, string inn)
    {
        Title = title;
        Address = address;
        Inn = inn;
    }
}

public class UpdateStoreRequest
{
    [MinLength(4), MaxLength(32)]
    public string? Title { get; init; }
    [MinLength(8), MaxLength(128)]
    public string? Address { get; init; }
    [MinLength(10), MaxLength(12)]
    public string? Inn { get; init; }
    [MinLength(11), MaxLength(12)]
    public string? Phone { get; init; }
    [Range(0, 1e12)]
    public int? WarehouseVolumeMl { get; init; }
}
