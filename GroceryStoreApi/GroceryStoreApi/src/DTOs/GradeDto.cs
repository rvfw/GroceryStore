using System.ComponentModel.DataAnnotations;

namespace GroceryStoreApi.DTOs;

public class GradeDto
{
    public int Id { get; init; }
    [Required, MinLength(4), MaxLength(32)]
    public string Title { get; init; }

    public GradeDto(int id, string title)
    {
        Id = id;
        Title = title;
    }
}

public class CreateGradeRequest
{
    [Required, MinLength(4), MaxLength(32)]
    public string Title { get; init; }

    public CreateGradeRequest(string title)
    {
        Title = title;
    }
}
