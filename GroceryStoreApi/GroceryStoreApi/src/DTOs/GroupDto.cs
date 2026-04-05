using GroceryStoreApi.Models;

namespace GroceryStoreApi.DTOs;

public class GroupDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;

    public GroupDto() { }

    public GroupDto(Group group)
    {
        Id = group.Id;
        Title = group.Title;
    }

    public GroupDto(int id, string title)
    {
        Id = id;
        Title = title;
    }
}

public class CreateGroupDto
{
    public string Title { get; set; } = string.Empty;

    public CreateGroupDto() { }

    public CreateGroupDto(string title)
    {
        Title = title;
    }
}