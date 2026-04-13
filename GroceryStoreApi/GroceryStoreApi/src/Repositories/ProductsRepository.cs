using GroceryStoreApi.Data;
using GroceryStoreApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GroceryStoreApi.Repositories;

public class ProductsRepository(ApplicationDbContext context) : IProductRepository
{
    public async Task<IEnumerable<Product>> GetAllAsync(int? categoryId = null, int? producerId = null)
    {
        var query = context.Products
            .Include(p => p.Category)
            .Include(p => p.Producer)
            .Include(p => p.Grade)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (producerId.HasValue)
            query = query.Where(p => p.ProducerId == producerId.Value);

        return await query.ToListAsync();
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

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        return await context.Categories.ToListAsync();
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

    public async Task<IEnumerable<Producer>> GetAllProducersAsync()
    {
        return await context.Producers.ToListAsync();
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

    public async Task<IEnumerable<Grade>> GetAllGradesAsync()
    {
        return await context.Grades.ToListAsync();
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
}
