using BusinessObjects.Models;
using Repositories.Interfaces;
using Services.Interfaces;

namespace Services.Implementations;
public class NewsArticleService : INewsArticleService
{
    private readonly INewsArticleRepository _repo;

    public NewsArticleService(INewsArticleRepository repo)
    {
        _repo = repo;
    }

    public Task<List<NewsArticle>> SearchAsync(string? q, bool? onlyActive = null) => _repo.SearchAsync(q, onlyActive);
    public Task<NewsArticle?> GetByIdAsync(string id) => _repo.GetByIdAsync(id);
    public Task CreateAsync(NewsArticle article, IEnumerable<int> tagIds) => _repo.CreateAsync(article, tagIds);
    public Task UpdateAsync(NewsArticle article, IEnumerable<int> tagIds) => _repo.UpdateAsync(article, tagIds);
    public Task DeleteAsync(string id) => _repo.DeleteAsync(id);
    public Task<List<NewsArticle>> HistoryByCreatorAsync(short creatorId) => _repo.HistoryByCreatorAsync(creatorId);
    public Task<List<NewsArticle>> ReportByCreatedDateAsync(DateTime start, DateTime end) => _repo.ReportByCreatedDateAsync(start, end);
}

