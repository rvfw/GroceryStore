using System.ComponentModel.DataAnnotations;
using GroceryStoreApi.Models;

namespace GroceryStoreApi.DTOs;

public class ProductDto
{
    public int Id { get; init;  }
    public string Title { get; init; }
    public string? ImageUrl { get; init; }
    public int CategoryId { get; init; }
    public string CategoryTitle { get; init; }
    public int ProducerId { get; init; }
    public string ProducerTitle { get; init; }
    public int? GradeId { get; init; }
    public string? GradeTitle { get; init; }
    public int? WeightG { get; init; }
    public int? VolumeMl { get; init; }
    public int? ShelfLifeDays { get; init; }

    public ProductDto(Product product) : this(product.Id, product.Title, product.CategoryId, product.Category?.Title,
        product.ProducerId, product.Producer?.Title, product.GradeId, product.Grade?.Title, product.ShelfLifeDays)
    {
        ImageUrl = product.ImageUrl;
        WeightG = product.WeightG;
        VolumeMl = product.VolumeMl;
        ShelfLifeDays = product.ShelfLifeDays;
    }

    public ProductDto(int id, string title, int categoryId, string? categoryTitle, int producerId, string? producerTitle, int? gradeId, string? gradeTitle, int? shelfLifeDays = null)
    {
        if(categoryTitle == null || producerTitle == null)
            throw new ArgumentException("category and producer title cannot be null.");
        Id = id;
        Title = title;
        CategoryId = categoryId;
        CategoryTitle = categoryTitle;
        ProducerId = producerId;
        ProducerTitle = producerTitle;
        GradeId = gradeId;
        GradeTitle = gradeTitle;
        ShelfLifeDays = shelfLifeDays;
    }
}

public class CreateProductRequest
{
    [MinLength(4), MaxLength(32)]
    public string Title { get; init; }
    [MinLength(4), MaxLength(128)]
    public string? ImageUrl { get; init; }
    public int CategoryId { get; init; }
    public int ProducerId { get; init; }
    [Range(0, 1e6)]
    public int? WeightG { get; init; }
    [Range(0, 1e6)]
    public int? VolumeMl { get; init; }
    public int? GradeId { get; init; }
    [Range(1, 1e6)]
    public int? ShelfLifeDays { get; init; }

    public CreateProductRequest(string title, int categoryId, int producerId)
    {
        Title = title;
        CategoryId = categoryId;
        ProducerId = producerId;
    }
}
