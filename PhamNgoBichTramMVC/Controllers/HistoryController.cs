using System.Security.Claims;
using Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PhamNgoBichTramMVC.Controllers;

[Authorize(Roles = "Staff")]
public class HistoryController : Controller
{
    private readonly INewsArticleService _news;

    public HistoryController(INewsArticleService news)
    {
        _news = news;
    }

    public async Task<IActionResult> Index()
    {
        var id = short.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var items = await _news.HistoryByCreatorAsync(id);
        return View(items);
    }
}


