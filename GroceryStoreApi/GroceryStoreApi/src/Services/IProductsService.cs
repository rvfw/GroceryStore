using GroceryStoreApi.DTOs;

namespace GroceryStoreApi.Services;

public interface IProductsService
{
    Task<IEnumerable<ProductDto>> GetAllAsync(int? categoryId = null, int? producerId = null);
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(CreateProductDto dto);
    
    Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
    Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto);
    
    Task<IEnumerable<ProducerDto>> GetAllProducersAsync();
    Task<ProducerDto> CreateProducerAsync(CreateProducerDto dto);
    
    Task<IEnumerable<GradeDto>> GetAllGradesAsync();
    Task<GradeDto> CreateGradeAsync(CreateGradeDto dto);
}
