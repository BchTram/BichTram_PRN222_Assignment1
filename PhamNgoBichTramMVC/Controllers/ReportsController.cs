using Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhamNgoBichTramMVC.Models;

namespace PhamNgoBichTramMVC.Controllers;

[Authorize(Roles = "Admin")]
public class ReportsController : Controller
{
    private readonly INewsArticleService _news;

    public ReportsController(INewsArticleService news)
    {
        _news = news;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(new ReportViewModel
        {
            StartDate = DateTime.Today.AddDays(-30),
            EndDate = DateTime.Today
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ReportViewModel model)
    {
        if (model.StartDate is null || model.EndDate is null)
        {
            ModelState.AddModelError("", "StartDate and EndDate are required.");
            return View(model);
        }

        var start = model.StartDate.Value.Date;
        var end = model.EndDate.Value.Date.AddDays(1).AddTicks(-1);
        model.Items = await _news.ReportByCreatedDateAsync(start, end);
        return View(model);
    }
}



