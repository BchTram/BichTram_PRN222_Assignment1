using BusinessObjects.Models;

namespace Repositories.Interfaces;

public interface INewsArticleRepository
{
    Task<NewsArticle?> GetByIdAsync(string id);
    Task<List<NewsArticle>> SearchAsync(string? q, bool? onlyActive = null);
    Task<List<NewsArticle>> HistoryByCreatorAsync(short creatorId);
    Task CreateAsync(NewsArticle article, IEnumerable<int> tagIds);
    Task UpdateAsync(NewsArticle article, IEnumerable<int> tagIds);
    Task DeleteAsync(string id);
    Task<List<NewsArticle>> ReportByCreatedDateAsync(DateTime start, DateTime end);
}


