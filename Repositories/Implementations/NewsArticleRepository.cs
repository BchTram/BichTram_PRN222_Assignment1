using DataAccessObjects.DAO;
using BusinessObjects.Models;
using Repositories.Interfaces;

namespace Repositories.Implementations;

public class NewsArticleRepository : INewsArticleRepository
{
    public Task<NewsArticle?> GetByIdAsync(string id) => NewsArticleDao.Instance.GetByIdAsync(id);

    public Task<List<NewsArticle>> SearchAsync(string? q, bool? onlyActive = null) =>
        NewsArticleDao.Instance.SearchAsync(q, onlyActive);

    public Task<List<NewsArticle>> HistoryByCreatorAsync(short creatorId) =>
        NewsArticleDao.Instance.HistoryByCreatorAsync(creatorId);

    public Task CreateAsync(NewsArticle article, IEnumerable<int> tagIds) =>
        NewsArticleDao.Instance.CreateAsync(article, tagIds);

    public Task UpdateAsync(NewsArticle article, IEnumerable<int> tagIds) =>
        NewsArticleDao.Instance.UpdateAsync(article, tagIds);

    public Task DeleteAsync(string id) => NewsArticleDao.Instance.DeleteAsync(id);

    public Task<List<NewsArticle>> ReportByCreatedDateAsync(DateTime start, DateTime end) =>
        NewsArticleDao.Instance.ReportByCreatedDateAsync(start, end);
}


