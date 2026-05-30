using Ardalis.Result;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;
using GroceryStoreApi.Repositories;
using GroceryStoreApi.Utils;

namespace GroceryStoreApi.Services;

public class ProductsService(IProductRepository repository) : IProductsService
{
    public async Task<Result<IEnumerable<ProductDto>>> FindProductsAsync(int? categoryId = null, int? producerId = null,
        string? query = "", int limit = 10)
    {
        var result = await repository.FindProductsAsync(categoryId, producerId, query ?? "", limit);
        if (!result.IsSuccess)
            return result.MapFailure<IEnumerable<Product>, IEnumerable<ProductDto>>();

        return Result<IEnumerable<ProductDto>>.Success(result.Value.Select(MapToDto));
    }

    public async Task<Result<ProductDto>> GetByIdAsync(int id)
    {
        var result = await repository.GetByIdAsync(id);
        return result.IsSuccess
            ? Result<ProductDto>.Success(MapToDto(result.Value))
            : result.MapFailure<Product, ProductDto>();
    }

    public async Task<Result<ProductDto>> CreateAsync(CreateProductRequest request)
    {
        var product = new Product
        {
            Title = request.Title,
            ImageUrl = request.ImageUrl,
            CategoryId = request.CategoryId,
            ProducerId = request.ProducerId,
            WeightG = request.WeightG,
            VolumeMl = request.VolumeMl,
            GradeId = request.GradeId,
            ShelfLifeDays = request.ShelfLifeDays
        };

        var result = await repository.CreateAsync(product);
        return result.Status == ResultStatus.Created
            ? Result<ProductDto>.Created(MapToDto(result.Value), result.Location ?? string.Empty)
            : result.MapFailure<Product, ProductDto>();
    }

    public async Task<Result<IEnumerable<CategoryDto>>> FindCategoriesAsync(string query = "", int limit = 10)
    {
        var result = await repository.FindCategoriesAsync(query, limit);
        if (!result.IsSuccess)
            return result.MapFailure<IEnumerable<Category>, IEnumerable<CategoryDto>>();

        return Result<IEnumerable<CategoryDto>>.Success(result.Value.Select(c => new CategoryDto(c.Id, c.Title)));
    }

    public async Task<Result<CategoryDto>> CreateCategoryAsync(CreateCategoryRequest request)
    {
        var category = new Category { Title = request.Title };
        var result = await repository.CreateCategoryAsync(category);
        return result.Status == ResultStatus.Created
            ? Result<CategoryDto>.Created(new CategoryDto(result.Value.Id, result.Value.Title), result.Location ?? string.Empty)
            : result.MapFailure<Category, CategoryDto>();
    }

    public async Task<Result<IEnumerable<ProducerDto>>> FindProducersAsync(string query = "", int limit = 10)
    {
        var result = await repository.FindProducersAsync(query, limit);
        if (!result.IsSuccess)
            return result.MapFailure<IEnumerable<Producer>, IEnumerable<ProducerDto>>();

        return Result<IEnumerable<ProducerDto>>.Success(result.Value.Select(p => new ProducerDto(p.Id, p.Title)));
    }

    public async Task<Result<ProducerDto>> CreateProducerAsync(CreateProducerRequest request)
    {
        var producer = new Producer { Title = request.Title };
        var result = await repository.CreateProducerAsync(producer);
        return result.Status == ResultStatus.Created
            ? Result<ProducerDto>.Created(new ProducerDto(result.Value.Id, result.Value.Title), result.Location ?? string.Empty)
            : result.MapFailure<Producer, ProducerDto>();
    }

    public async Task<Result<IEnumerable<GradeDto>>> FindGradesAsync(string query = "", int limit = 10)
    {
        var result = await repository.FindGradesAsync(query, limit);
        if (!result.IsSuccess)
            return result.MapFailure<IEnumerable<Grade>, IEnumerable<GradeDto>>();

        return Result<IEnumerable<GradeDto>>.Success(result.Value.Select(g => new GradeDto(g.Id, g.Title)));
    }

    public async Task<Result<GradeDto>> CreateGradeAsync(CreateGradeRequest request)
    {
        var grade = new Grade { Title = request.Title };
        var result = await repository.CreateGradeAsync(grade);
        return result.Status == ResultStatus.Created
            ? Result<GradeDto>.Created(new GradeDto(result.Value.Id, result.Value.Title), result.Location ?? string.Empty)
            : result.MapFailure<Grade, GradeDto>();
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
            product.Grade?.Title,
            product.ShelfLifeDays
        )
        {
            ImageUrl = product.ImageUrl,
            WeightG = product.WeightG,
            VolumeMl = product.VolumeMl,
            ShelfLifeDays = product.ShelfLifeDays
        };
    }
}
