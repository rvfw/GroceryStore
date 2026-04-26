using GroceryStoreApi.Data;
using GroceryStoreApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GroceryStoreApi.Repositories;

public class ProductsRepository(ApplicationDbContext context) : IProductRepository
{
    public async Task<IEnumerable<Product>> FindProductsAsync(int? categoryId = null, int? producerId = null,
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

        return await FindByTitle(resultQuery, query)
            .Take(limit < 0 ? 0 : limit).ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await context.Products
            .Include(p => p.Category)
            .Include(p => p.Producer)
            .Include(p => p.Grade)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        context.Products.Add(product);
        await context.SaveChangesAsync();

        return await context.Products
            .Include(p => p.Category)
            .Include(p => p.Producer)
            .Include(p => p.Grade)
            .FirstAsync(p => p.Id == product.Id);
    }

    public async Task<IEnumerable<Category>> FindCategoriesAsync(string query = "", int limit = 10)
    {
        return await FindByTitle(context.Categories, query)
            .Take(limit < 0 ? 0 : limit).ToListAsync();
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        return await context.Categories.FindAsync(id);
    }

    public async Task<Category> CreateCategoryAsync(Category category)
    {
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        return category;
    }

    public async Task<IEnumerable<Producer>> FindProducersAsync(string query = "", int limit = 10)
    {
        return await FindByTitle(context.Producers, query)
            .Take(limit < 0 ? 0 : limit).ToListAsync();
    }

    public async Task<Producer?> GetProducerByIdAsync(int id)
    {
        return await context.Producers.FindAsync(id);
    }

    public async Task<Producer> CreateProducerAsync(Producer producer)
    {
        context.Producers.Add(producer);
        await context.SaveChangesAsync();
        return producer;
    }

    public async Task<IEnumerable<Grade>> FindGradesAsync(string query = "", int limit = 10)
    {
        return await FindByTitle(context.Grades, query)
            .Take(limit < 0 ? 0 : limit).ToListAsync();
    }

    public async Task<Grade?> GetGradeByIdAsync(int id)
    {
        return await context.Grades.FindAsync(id);
    }

    public async Task<Grade> CreateGradeAsync(Grade grade)
    {
        context.Grades.Add(grade);
        await context.SaveChangesAsync();
        return grade;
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