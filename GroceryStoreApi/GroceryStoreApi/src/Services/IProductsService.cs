using GroceryStoreApi.DTOs;

namespace GroceryStoreApi.Services;

public interface IProductsService
{
    Task<IEnumerable<ProductDto>> GetAllAsync(int? categoryId = null, int? producerId = null);
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(CreateProductRequest request);
    
    Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
    Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request);
    
    Task<IEnumerable<ProducerDto>> GetAllProducersAsync();
    Task<ProducerDto> CreateProducerAsync(CreateProducerRequest request);
    
    Task<IEnumerable<GradeDto>> GetAllGradesAsync();
    Task<GradeDto> CreateGradeAsync(CreateGradeRequest request);
}
