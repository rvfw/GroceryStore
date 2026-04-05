using GroceryStoreApi.Models;

namespace GroceryStoreApi.DTOs;

public class StoreDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Address { get; set; }
    public string Inn { get; set; }
    public string? Phone { get; set; }

    public StoreDto() { }

    public StoreDto(Store store)
    {
        Id = store.Id;
        Title = store.Title;
        Address = store.Address;
        Inn = store.Inn;
        Phone = store.Phone;
    }

    public StoreDto(int id, string title, string address, string inn, string? phone = null)
    {
        Id = id;
        Title = title;
        Address = address;
        Inn = inn;
        Phone = phone;
    }
}

public class CreateStoreDto
{
    public string Title { get; set; }
    public string Address { get; set; }
    public string Inn { get; set; }
    public string? Phone { get; set; }

    public CreateStoreDto() { }

    public CreateStoreDto(string title, string address, string inn)
    {
        Title = title;
        Address = address;
        Inn = inn;
    }
}

public class UpdateStoreDto
{
    public string? Title { get; set; }
    public string? Address { get; set; }
    public string? Inn { get; set; }
    public string? Phone { get; set; }
}