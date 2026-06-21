using BusinessObjects.Models;
using DataAccessObjects.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects.DAO;

public sealed class TagDao
{
    private static readonly Lazy<TagDao> _instance = new(() => new TagDao());

    private TagDao()
    {
    }

    public static TagDao Instance => _instance.Value;

    public async Task<List<Tag>> GetAllAsync()
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        return await db.Tags.AsNoTracking().OrderBy(t => t.TagID).ToListAsync();
    }
}


