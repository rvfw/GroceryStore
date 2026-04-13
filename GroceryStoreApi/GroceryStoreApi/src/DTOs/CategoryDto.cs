using System.ComponentModel.DataAnnotations;

namespace GroceryStoreApi.DTOs;

public class CategoryDto
{
    public int Id { get; init; }
    public string Title { get; init; }
    
    public CategoryDto(int id, string title)
    {
        Id = id;
        Title = title;
    }
}

public class CreateCategoryRequest
{
    [Required, MinLength(4), MaxLength(32)]
    public string Title { get; init; }

    public CreateCategoryRequest(string title)
    {
        Title = title;
    }
}
