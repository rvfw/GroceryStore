namespace GroceryStoreApi.Models;

public class Product : IHaveTitle
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public int ProducerId { get; set; }
    public Producer Producer { get; set; } = null!;

    public int? GradeId { get; set; }
    public Grade? Grade { get; set; }

    public int? WeightG { get; set; }
    public int? VolumeMl { get; set; }
    public int? ShelfLifeDays { get; set; }
}
