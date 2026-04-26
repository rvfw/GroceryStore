using GroceryStoreApi.Models;

namespace GroceryStoreApi.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> FindProductsAsync(int? categoryId = null, int? producerId = null,
        string query = "", int limit = 10);
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(Product product);

    Task<IEnumerable<Category>> FindCategoriesAsync(string query = "", int limit = 10);
    Task<Category?> GetCategoryByIdAsync(int id);
    Task<Category> CreateCategoryAsync(Category category);

    Task<IEnumerable<Producer>> FindProducersAsync(string query = "", int limit = 10);
    Task<Producer?> GetProducerByIdAsync(int id);
    Task<Producer> CreateProducerAsync(Producer producer);

    Task<IEnumerable<Grade>> FindGradesAsync(string query = "", int limit = 10);
    Task<Grade?> GetGradeByIdAsync(int id);
    Task<Grade> CreateGradeAsync(Grade grade);
}