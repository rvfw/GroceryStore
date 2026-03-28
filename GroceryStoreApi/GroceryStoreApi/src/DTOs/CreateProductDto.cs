namespace GroceryStoreApi.DTOs;

public class CreateProductDto
{
    public string Title { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int CategoryId { get; set; }
    public int ProducerId { get; set; }
    public float? WeightG { get; set; }
    public float? VolumeMl { get; set; }
    public int? GradeId { get; set; }

    public CreateProductDto() { }

    public CreateProductDto(string title, int categoryId, int producerId)
    {
        Title = title;
        CategoryId = categoryId;
        ProducerId = producerId;
    }
}