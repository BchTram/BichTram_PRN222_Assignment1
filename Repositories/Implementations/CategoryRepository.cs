using DataAccessObjects.DAO;
using BusinessObjects.Models;
using Repositories.Interfaces;

namespace Repositories.Implementations;

public class CategoryRepository : ICategoryRepository
{
    public Task<Category?> GetByIdAsync(short id) => CategoryDao.Instance.GetByIdAsync(id);
    public Task<List<Category>> SearchAsync(string? q) => CategoryDao.Instance.SearchAsync(q);
    public Task CreateAsync(Category category) => CategoryDao.Instance.CreateAsync(category);
    public Task UpdateAsync(Category category) => CategoryDao.Instance.UpdateAsync(category);
    public Task<bool> CanDeleteAsync(short id) => CategoryDao.Instance.CanDeleteAsync(id);
    public Task DeleteAsync(short id) => CategoryDao.Instance.DeleteAsync(id);
}