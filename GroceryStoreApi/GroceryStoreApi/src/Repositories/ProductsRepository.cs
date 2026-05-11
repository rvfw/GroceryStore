using Ardalis.Result;
using GroceryStoreApi.Data;
using GroceryStoreApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GroceryStoreApi.Repositories;

public class ProductsRepository(ApplicationDbContext context) : IProductRepository
{
    public async Task<Result<IEnumerable<Product>>> FindProductsAsync(int? categoryId = null, int? producerId = null,
        string query = "", int limit = 10)
    {
        var resultQuery = context.Products
            .Include(p => p.Category)
            .Include(p => p.Producer)
            .Include(p => p.Grade)
            .AsQueryable();

        if (categoryId.HasValue)
            resultQuery = resultQuery.Where(p => p.CategoryId == categoryId.Value);

        if (producerId.HasValue)
            resultQuery = resultQuery.Where(p => p.ProducerId == producerId.Value);

        var result = await FindByTitle(resultQuery, query)
            .Take(limit < 0 ? 0 : limit).ToListAsync();
        return Result<IEnumerable<Product>>.Success(result);
    }

    public async Task<Result<Product>> GetByIdAsync(int id)
    {
        var product = await context.Products
            .Include(p => p.Category)
            .Include(p => p.Producer)
            .Include(p => p.Grade)
            .FirstOrDefaultAsync(p => p.Id == id);
        return product == null
            ? Result<Product>.NotFound("Product was not found.")
            : Result<Product>.Success(product);
    }

    public async Task<Result<Product>> CreateAsync(Product product)
    {
        context.Products.Add(product);
        await context.SaveChangesAsync();

        var created = await context.Products
            .Include(p => p.Category)
            .Include(p => p.Producer)
            .Include(p => p.Grade)
            .FirstAsync(p => p.Id == product.Id);
        return Result<Product>.Created(created);
    }

    public async Task<Result<IEnumerable<Category>>> FindCategoriesAsync(string query = "", int limit = 10)
    {
        var result = await FindByTitle(context.Categories, query)
            .Take(limit < 0 ? 0 : limit).ToListAsync();
        return Result<IEnumerable<Category>>.Success(result);
    }

    public async Task<Result<Category>> GetCategoryByIdAsync(int id)
    {
        var category = await context.Categories.FindAsync(id);
        return category == null
            ? Result<Category>.NotFound("Category was not found.")
            : Result<Category>.Success(category);
    }

    public async Task<Result<Category>> CreateCategoryAsync(Category category)
    {
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        return Result<Category>.Created(category);
    }

    public async Task<Result<IEnumerable<Producer>>> FindProducersAsync(string query = "", int limit = 10)
    {
        var result = await FindByTitle(context.Producers, query)
            .Take(limit < 0 ? 0 : limit).ToListAsync();
        return Result<IEnumerable<Producer>>.Success(result);
    }

    public async Task<Result<Producer>> GetProducerByIdAsync(int id)
    {
        var producer = await context.Producers.FindAsync(id);
        return producer == null
            ? Result<Producer>.NotFound("Producer was not found.")
            : Result<Producer>.Success(producer);
    }

    public async Task<Result<Producer>> CreateProducerAsync(Producer producer)
    {
        context.Producers.Add(producer);
        await context.SaveChangesAsync();
        return Result<Producer>.Created(producer);
    }

    public async Task<Result<IEnumerable<Grade>>> FindGradesAsync(string query = "", int limit = 10)
    {
        var result = await FindByTitle(context.Grades, query)
            .Take(limit < 0 ? 0 : limit).ToListAsync();
        return Result<IEnumerable<Grade>>.Success(result);
    }

    public async Task<Result<Grade>> GetGradeByIdAsync(int id)
    {
        var grade = await context.Grades.FindAsync(id);
        return grade == null
            ? Result<Grade>.NotFound("Grade was not found.")
            : Result<Grade>.Success(grade);
    }

    public async Task<Result<Grade>> CreateGradeAsync(Grade grade)
    {
        context.Grades.Add(grade);
        await context.SaveChangesAsync();
        return Result<Grade>.Created(grade);
    }

    private IQueryable<T> FindByTitle<T>(IQueryable<T> resultQuery, string query) where T : IHaveTitle
    {
        var normalizedQuery = query?.Trim();
        if (!string.IsNullOrWhiteSpace(normalizedQuery))
        {
            if (context.Database.IsNpgsql())
                resultQuery = resultQuery.Where(c => EF.Functions.ILike(c.Title, $"%{normalizedQuery}%"));
            else
            {
                var loweredQuery = normalizedQuery.ToLowerInvariant();
                resultQuery = resultQuery.Where(c => c.Title.ToLower().Contains(loweredQuery));
            }
        }

        return resultQuery;
    }
}
