namespace GroceryStoreApi.DTOs;

public class GradeDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;

    public GradeDto(int id, string title)
    {
        Id = id;
        Title = title;
    }
}

public class CreateGradeDto
{
    public string Title { get; set; } = string.Empty;

    public CreateGradeDto(string title)
    {
        Title = title;
    }
}
