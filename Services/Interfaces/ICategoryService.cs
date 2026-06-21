using BusinessObjects.Models;

namespace Services.Interfaces;

public interface ICategoryService
{
    Task<List<Category>> SearchAsync(string? q);
    Task<Category?> GetByIdAsync(short id);
    Task CreateAsync(Category category);
    Task UpdateAsync(Category category);
    Task<bool> CanDeleteAsync(short id);
    Task DeleteAsync(short id);
}
