using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;
using GroceryStoreApi.Repositories;

namespace GroceryStoreApi.Services;

public class ProductsService(IProductRepository repository) : IProductsService
{
    public async Task<IEnumerable<ProductDto>> FindProductsAsync(int? categoryId = null, int? producerId = null,
        string? query = "", int limit = 10)
    {
        var products = await repository.FindProductsAsync(categoryId, producerId, query, limit);
        return products.Select(MapToDto);
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await repository.GetByIdAsync(id);
        return product == null ? null : MapToDto(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request)
    {
        var product = new Product
        {
            Title = request.Title,
            ImageUrl = request.ImageUrl,
            CategoryId = request.CategoryId,
            ProducerId = request.ProducerId,
            WeightG = request.WeightG,
            VolumeMl = request.VolumeMl,
            GradeId = request.GradeId
        };

        var createdProduct = await repository.CreateAsync(product);
        return MapToDto(createdProduct);
    }

    public async Task<IEnumerable<CategoryDto>> FindCategoriesAsync(string query = "", int limit = 10)
    {
        var categories = await repository.FindCategoriesAsync(query, limit);
        return categories.Select(c => new CategoryDto(c.Id, c.Title));
    }

    public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request)
    {
        var category = new Category { Title = request.Title };
        var createdCategory = await repository.CreateCategoryAsync(category);
        return new CategoryDto(createdCategory.Id, createdCategory.Title);
    }

    public async Task<IEnumerable<ProducerDto>> FindProducersAsync(string query = "", int limit = 10)
    {
        var producers = await repository.FindProducersAsync(query, limit);
        return producers.Select(p => new ProducerDto(p.Id, p.Title));
    }

    public async Task<ProducerDto> CreateProducerAsync(CreateProducerRequest request)
    {
        var producer = new Producer { Title = request.Title };
        var createdProducer = await repository.CreateProducerAsync(producer);
        return new ProducerDto(createdProducer.Id, createdProducer.Title);
    }

    public async Task<IEnumerable<GradeDto>> FindGradesAsync(string query = "", int limit = 10)
    {
        var grades = await repository.FindGradesAsync(query, limit);
        return grades.Select(g => new GradeDto(g.Id, g.Title));
    }

    public async Task<GradeDto> CreateGradeAsync(CreateGradeRequest request)
    {
        var grade = new Grade { Title = request.Title };
        var createdGrade = await repository.CreateGradeAsync(grade);
        return new GradeDto(createdGrade.Id, createdGrade.Title);
    }

    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto(
            product.Id,
            product.Title,
            product.CategoryId,
            product.Category.Title,
            product.ProducerId,
            product.Producer.Title,
            product.GradeId,
            product.Grade?.Title
        )
        {
            ImageUrl = product.ImageUrl,
            WeightG = product.WeightG,
            VolumeMl = product.VolumeMl
        };
    }
}
