namespace GroceryStoreApi.Models;

public class Product
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }

    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public int ProducerId { get; set; }
    public Producer Producer { get; set; } = null!;

    public int? GradeId { get; set; }
    public Grade? Grade { get; set; }

    public float? WeightG { get; set; }
    public float? VolumeMl { get; set; }
}
