using GroceryStoreApi.Models;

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

    public ProductDto(Product product)
    {
        Id = product.Id;
        Title = product.Title;
        ImageUrl = product.ImageUrl;
        CategoryId = product.CategoryId;
        CategoryTitle = product.Category.Title;
        ProducerId = product.ProducerId;
        ProducerTitle = product.Producer.Title;
        WeightG = product.WeightG;
        VolumeMl = product.VolumeMl;
    }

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

public class CreateProductDto
{
    public string Title { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int CategoryId { get; set; }
    public int ProducerId { get; set; }
    public float? WeightG { get; set; }
    public float? VolumeMl { get; set; }
    public int? GradeId { get; set; }

    public CreateProductDto()
    {
    }

    public CreateProductDto(string title, int categoryId, int producerId)
    {
        Title = title;
        CategoryId = categoryId;
        ProducerId = producerId;
    }
}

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