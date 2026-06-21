using System.Security.Claims;
using BusinessObjects.Models;
using Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PhamNgoBichTramMVC.Models;

namespace PhamNgoBichTramMVC.Controllers;

[Authorize(Roles = "Staff")]
public class NewsArticlesController : Controller
{
    private readonly INewsArticleService _news;
    private readonly ICategoryService _categories;
    private readonly ITagService _tags;

    public NewsArticlesController(INewsArticleService news, ICategoryService categories, ITagService tags)
    {
        _news = news;
        _categories = categories;
        _tags = tags;
    }

    public async Task<IActionResult> Index(string? q = null)
    {
        ViewData["Query"] = q;
        var items = await _news.SearchAsync(q);
        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateLookupsAsync();
        return PartialView("_Edit", new NewsArticleEditViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NewsArticleEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateLookupsAsync();
            return PartialView("_Edit", model);
        }

        var userId = short.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var now = DateTime.Now;

        var entity = new NewsArticle
        {
            NewsArticleID = model.NewsArticleID,
            NewsTitle = model.NewsTitle,
            Headline = model.Headline,
            CreatedDate = now,
            NewsContent = model.NewsContent,
            NewsSource = model.NewsSource,
            CategoryID = model.CategoryID,
            NewsStatus = model.NewsStatus,
            CreatedByID = userId,
            UpdatedByID = userId,
            ModifiedDate = now
        };

        await _news.CreateAsync(entity, model.SelectedTagIDs);
        return Json(new { success = true });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var entity = await _news.GetByIdAsync(id);
        if (entity is null) return NotFound();
        await PopulateLookupsAsync();
        return PartialView("_Edit", NewsArticleEditViewModel.FromEntity(entity));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(NewsArticleEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateLookupsAsync();
            return PartialView("_Edit", model);
        }

        var existing = await _news.GetByIdAsync(model.NewsArticleID);
        if (existing is null) return NotFound();

        var userId = short.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        existing.NewsTitle = model.NewsTitle;
        existing.Headline = model.Headline;
        existing.NewsContent = model.NewsContent;
        existing.NewsSource = model.NewsSource;
        existing.CategoryID = model.CategoryID;
        existing.NewsStatus = model.NewsStatus;
        existing.UpdatedByID = userId;
        existing.ModifiedDate = DateTime.Now;

        await _news.UpdateAsync(existing, model.SelectedTagIDs);
        return Json(new { success = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        await _news.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateLookupsAsync()
    {
        var cats = await _categories.SearchAsync(null);
        ViewBag.Categories = new SelectList(cats, "CategoryID", "CategoryName");

        var tags = await _tags.GetAllAsync();
        ViewBag.Tags = tags;
    }
}

