using System.ComponentModel.DataAnnotations;
using GroceryStoreApi.Models;

namespace GroceryStoreApi.DTOs;

public class GroupDto
{
    public int Id { get; init; }
    public int StoreId { get; init; }

    [Required, MinLength(4), MaxLength(32)]
    public string Title { get; init; }

    public GroupDto(Group group) : this(group.Id, group.StoreId, group.Title)
    {
    }

    public GroupDto(int id, int storeId, string title)
    {
        Id = id;
        StoreId = storeId;
        Title = title;
    }
}

public class CreateGroupRequest
{
    public int StoreId { get; init; }

    [Required, MinLength(4), MaxLength(32)]
    public string Title { get; init; }

    public CreateGroupRequest(int storeId, string title)
    {
        StoreId = storeId;
        Title = title;
    }
}