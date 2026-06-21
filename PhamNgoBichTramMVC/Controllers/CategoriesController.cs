using Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PhamNgoBichTramMVC.Models;

namespace PhamNgoBichTramMVC.Controllers;

[Authorize(Roles = "Staff")]
public class CategoriesController : Controller
{
    private readonly ICategoryService _categories;

    public CategoriesController(ICategoryService categories)
    {
        _categories = categories;
    }

    public async Task<IActionResult> Index(string? q = null)
    {
        ViewData["Query"] = q;
        var items = await _categories.SearchAsync(q);
        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateParentsAsync();
        return PartialView("_Edit", new CategoryEditViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateParentsAsync();
            return PartialView("_Edit", model);
        }

        await _categories.CreateAsync(model.ToEntity());
        return Json(new { success = true });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(short id)
    {
        var entity = await _categories.GetByIdAsync(id);
        if (entity is null) return NotFound();
        await PopulateParentsAsync(id);
        return PartialView("_Edit", CategoryEditViewModel.FromEntity(entity));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateParentsAsync(model.CategoryID);
            return PartialView("_Edit", model);
        }

        await _categories.UpdateAsync(model.ToEntity());
        return Json(new { success = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(short id)
    {
        if (!await _categories.CanDeleteAsync(id))
        {
            TempData["Error"] = "Cannot delete this category because it is used by one or more news articles.";
            return RedirectToAction(nameof(Index));
        }

        await _categories.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateParentsAsync(short? excludeId = null)
    {
        var all = await _categories.SearchAsync(null);
        if (excludeId is not null)
        {
            all = all.Where(c => c.CategoryID != excludeId.Value).ToList();
        }

        ViewBag.ParentCategories = new SelectList(all, "CategoryID", "CategoryName");
    }
}


