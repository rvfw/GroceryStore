namespace GroceryStoreApi.DTOs;

public class UpdateProductDto
{
    public string? Title { get; set; }
    public string? ImageUrl { get; set; }
    public int? CategoryId { get; set; }
    public int? ProducerId { get; set; }
    public float? WeightG { get; set; }
    public float? VolumeMl { get; set; }
    public int? GradeId { get; set; }
}