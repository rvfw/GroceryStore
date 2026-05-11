using Ardalis.Result;
using GroceryStoreApi.Models;

namespace GroceryStoreApi.Repositories;

public interface IProductRepository
{
    Task<Result<IEnumerable<Product>>> FindProductsAsync(int? categoryId = null, int? producerId = null,
        string query = "", int limit = 10);
    Task<Result<Product>> GetByIdAsync(int id);
    Task<Result<Product>> CreateAsync(Product product);

    Task<Result<IEnumerable<Category>>> FindCategoriesAsync(string query = "", int limit = 10);
    Task<Result<Category>> GetCategoryByIdAsync(int id);
    Task<Result<Category>> CreateCategoryAsync(Category category);

    Task<Result<IEnumerable<Producer>>> FindProducersAsync(string query = "", int limit = 10);
    Task<Result<Producer>> GetProducerByIdAsync(int id);
    Task<Result<Producer>> CreateProducerAsync(Producer producer);

    Task<Result<IEnumerable<Grade>>> FindGradesAsync(string query = "", int limit = 10);
    Task<Result<Grade>> GetGradeByIdAsync(int id);
    Task<Result<Grade>> CreateGradeAsync(Grade grade);
}
