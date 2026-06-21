using BusinessObjects.Models;

namespace Services.Interfaces;
public interface INewsArticleService
{
    Task<List<NewsArticle>> SearchAsync(string? q, bool? onlyActive = null);
    Task<NewsArticle?> GetByIdAsync(string id);
    Task CreateAsync(NewsArticle article, IEnumerable<int> tagIds);
    Task UpdateAsync(NewsArticle article, IEnumerable<int> tagIds);
    Task DeleteAsync(string id);
    Task<List<NewsArticle>> HistoryByCreatorAsync(short creatorId);
    Task<List<NewsArticle>> ReportByCreatedDateAsync(DateTime start, DateTime end);
}
