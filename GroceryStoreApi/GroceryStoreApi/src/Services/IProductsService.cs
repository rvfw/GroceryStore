using Ardalis.Result;
using GroceryStoreApi.DTOs;

namespace GroceryStoreApi.Services;

public interface IProductsService
{
    Task<Result<IEnumerable<ProductDto>>> FindProductsAsync(int? categoryId = null, int? producerId = null,
        string? query = "", int limit = 10);
    Task<Result<ProductDto>> GetByIdAsync(int id);
    Task<Result<ProductDto>> CreateAsync(CreateProductRequest request);
    
    Task<Result<IEnumerable<CategoryDto>>> FindCategoriesAsync(string query = "", int limit = 10);
    Task<Result<CategoryDto>> CreateCategoryAsync(CreateCategoryRequest request);
    
    Task<Result<IEnumerable<ProducerDto>>> FindProducersAsync(string query = "", int limit = 10);
    Task<Result<ProducerDto>> CreateProducerAsync(CreateProducerRequest request);
    
    Task<Result<IEnumerable<GradeDto>>> FindGradesAsync(string query = "", int limit = 10);
    Task<Result<GradeDto>> CreateGradeAsync(CreateGradeRequest request);
}
