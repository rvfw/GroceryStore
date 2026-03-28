using GroceryStoreApi.Models;

namespace GroceryStoreApi.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync(int? categoryId = null, int? producerId = null);
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(Product product);
    
    Task<IEnumerable<Category>> GetAllCategoriesAsync();
    Task<Category?> GetCategoryByIdAsync(int id);
    Task<Category> CreateCategoryAsync(Category category);
    
    Task<IEnumerable<Producer>> GetAllProducersAsync();
    Task<Producer?> GetProducerByIdAsync(int id);
    Task<Producer> CreateProducerAsync(Producer producer);
    
    Task<IEnumerable<Grade>> GetAllGradesAsync();
    Task<Grade?> GetGradeByIdAsync(int id);
    Task<Grade> CreateGradeAsync(Grade grade);
}
