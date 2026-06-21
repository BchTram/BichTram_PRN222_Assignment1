using BusinessObjects.Models;
using DataAccessObjects.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects.DAO;

public sealed class CategoryDao
{
    private static readonly Lazy<CategoryDao> _instance = new(() => new CategoryDao());

    private CategoryDao()
    {
    }

    public static CategoryDao Instance => _instance.Value;

    public async Task<Category?> GetByIdAsync(short id)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        return await db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.CategoryID == id);
    }

    public async Task<List<Category>> SearchAsync(string? q)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        var query = db.Categories.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(c => c.CategoryName.Contains(q) || c.CategoryDesciption.Contains(q));
        }

        return await query.OrderBy(c => c.CategoryID).ToListAsync();
    }

    public async Task CreateAsync(Category category)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        db.Categories.Add(category);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        db.Categories.Update(category);
        await db.SaveChangesAsync();
    }

    public async Task<bool> CanDeleteAsync(short id)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        return !await db.NewsArticles.AsNoTracking().AnyAsync(n => n.CategoryID == id);
    }

    public async Task DeleteAsync(short id)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        var entity = await db.Categories.FirstOrDefaultAsync(c => c.CategoryID == id);
        if (entity is null) return;
        db.Categories.Remove(entity);
        await db.SaveChangesAsync();
    }
}


