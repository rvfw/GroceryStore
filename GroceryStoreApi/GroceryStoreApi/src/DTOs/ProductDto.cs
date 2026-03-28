namespace GroceryStoreApi.DTOs;

public class ProductDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int CategoryId { get; set; }
    public string CategoryTitle { get; set; } = string.Empty;
    public int ProducerId { get; set; }
    public string ProducerTitle { get; set; } = string.Empty;
    public int? GradeId { get; set; }
    public string? GradeTitle { get; set; }
    public float? WeightG { get; set; }
    public float? VolumeMl { get; set; }

    public ProductDto(int id, string title, int categoryId, string categoryTitle, int producerId, string producerTitle)
    {
        Id = id;
        Title = title;
        CategoryId = categoryId;
        CategoryTitle = categoryTitle;
        ProducerId = producerId;
        ProducerTitle = producerTitle;
    }
}