using Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhamNgoBichTramMVC.Models;

namespace PhamNgoBichTramMVC.Controllers;
[Authorize(Roles = "Admin")]
public class AccountsController : Controller
{
    private readonly ISystemAccountService _accounts;

    public AccountsController(ISystemAccountService accounts)
    {
        _accounts = accounts;
    }

    public async Task<IActionResult> Index(string? q = null)
    {
        ViewData["Query"] = q;
        var items = await _accounts.SearchAsync(q);
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return PartialView("_Edit", new SystemAccountEditViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SystemAccountEditViewModel model)
    {
        if (!ModelState.IsValid) return PartialView("_Edit", model);
        await _accounts.CreateAsync(model.ToEntity());
        return Json(new { success = true });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(short id)
    {
        var entity = await _accounts.GetByIdAsync(id);
        if (entity is null) return NotFound();
        return PartialView("_Edit", SystemAccountEditViewModel.FromEntity(entity));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SystemAccountEditViewModel model)
    {
        if (!ModelState.IsValid) return PartialView("_Edit", model);
        await _accounts.UpdateAsync(model.ToEntity());
        return Json(new { success = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(short id)
    {
        await _accounts.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}


