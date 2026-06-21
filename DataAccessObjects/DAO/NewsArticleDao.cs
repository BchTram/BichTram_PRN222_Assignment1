using BusinessObjects.Models;
using DataAccessObjects.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects.DAO;

public sealed class NewsArticleDao
{
    private static readonly Lazy<NewsArticleDao> _instance = new(() => new NewsArticleDao());

    private NewsArticleDao()
    {
    }

    public static NewsArticleDao Instance => _instance.Value;

    public async Task<NewsArticle?> GetByIdAsync(string id)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        return await db.NewsArticles.AsNoTracking()
            .Include(n => n.Category)
            .Include(n => n.NewsTags).ThenInclude(nt => nt.Tag)
            .FirstOrDefaultAsync(n => n.NewsArticleID == id);
    }

    public async Task<List<NewsArticle>> SearchAsync(string? q, bool? onlyActive = null)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        var query = db.NewsArticles.AsNoTracking()
            .Include(n => n.Category)
            .Include(n => n.CreatedBy)
            .AsQueryable();

        if (onlyActive == true)
        {
            query = query.Where(n => n.NewsStatus == true);
        }

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(n =>
                (n.NewsTitle ?? "").Contains(q) ||
                n.Headline.Contains(q) ||
                (n.NewsSource ?? "").Contains(q));
        }

        return await query.OrderByDescending(n => n.CreatedDate ?? DateTime.MinValue).ToListAsync();
    }

    public async Task<List<NewsArticle>> HistoryByCreatorAsync(short creatorId)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        return await db.NewsArticles.AsNoTracking()
            .Include(n => n.Category)
            .Where(n => n.CreatedByID == creatorId)
            .OrderByDescending(n => n.CreatedDate ?? DateTime.MinValue)
            .ToListAsync();
    }

    public async Task CreateAsync(NewsArticle article, IEnumerable<int> tagIds)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        db.NewsArticles.Add(article);
        foreach (var tagId in tagIds.Distinct())
        {
            db.NewsTags.Add(new NewsTag { NewsArticleID = article.NewsArticleID, TagID = tagId });
        }
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(NewsArticle article, IEnumerable<int> tagIds)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();

        db.NewsArticles.Update(article);

        var existing = await db.NewsTags.Where(nt => nt.NewsArticleID == article.NewsArticleID).ToListAsync();
        db.NewsTags.RemoveRange(existing);
        foreach (var tagId in tagIds.Distinct())
        {
            db.NewsTags.Add(new NewsTag { NewsArticleID = article.NewsArticleID, TagID = tagId });
        }

        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(string id)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        var entity = await db.NewsArticles.FirstOrDefaultAsync(n => n.NewsArticleID == id);
        if (entity is null) return;

        var tags = await db.NewsTags.Where(nt => nt.NewsArticleID == id).ToListAsync();
        if (tags.Count > 0)
        {
            db.NewsTags.RemoveRange(tags);
        }

        db.NewsArticles.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<List<NewsArticle>> ReportByCreatedDateAsync(DateTime start, DateTime end)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        return await db.NewsArticles.AsNoTracking()
            .Include(n => n.Category)
            .Include(n => n.CreatedBy)
            .Where(n => n.CreatedDate >= start && n.CreatedDate <= end)
            .OrderByDescending(n => n.CreatedDate ?? DateTime.MinValue)
            .ToListAsync();
    }
}

