using Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PhamNgoBichTramMVC.Controllers;

public class NewsController : Controller
{
    private readonly INewsArticleService _news;

    public NewsController(INewsArticleService news)
    {
        _news = news;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(string? q = null)
    {
        ViewData["Query"] = q;
        var items = await _news.SearchAsync(q, onlyActive: true);
        return View(items);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(string id)
    {
        var item = await _news.GetByIdAsync(id);
        if (item is null || item.NewsStatus != true) return NotFound();
        return View(item);
    }
}


