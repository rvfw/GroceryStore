namespace GroceryStoreApi.DTOs;

public class CategoryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    
    public CategoryDto(int id, string title)
    {
        Id = id;
        Title = title;
    }
}

public class CreateCategoryDto
{
    public string Title { get; set; } = string.Empty;

    public CreateCategoryDto(string title)
    {
        Title = title;
    }
}
