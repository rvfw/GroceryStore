using GroceryStoreApi.DTOs;

namespace GroceryStoreApi.Services;

public interface IProductsService
{
    Task<IEnumerable<ProductDto>> FindProductsAsync(int? categoryId = null, int? producerId = null,
        string? query = "", int limit = 10);
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(CreateProductRequest request);
    
    Task<IEnumerable<CategoryDto>> FindCategoriesAsync(string query = "", int limit = 10);
    Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request);
    
    Task<IEnumerable<ProducerDto>> FindProducersAsync(string query = "", int limit = 10);
    Task<ProducerDto> CreateProducerAsync(CreateProducerRequest request);
    
    Task<IEnumerable<GradeDto>> FindGradesAsync(string query = "", int limit = 10);
    Task<GradeDto> CreateGradeAsync(CreateGradeRequest request);
}
