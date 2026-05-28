using Microsoft.AspNetCore.Mvc;
using QuanLyTaiChinhCaNhan.Models.ViewModels;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class AIBudgetController : AppControllerBase
{
    private readonly AIBudgetService _aIBudgetService;

    public AIBudgetController(AIBudgetService aIBudgetService)
    {
        _aIBudgetService = aIBudgetService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _aIBudgetService.SuggestAsync(GetCurrentUserId()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(AIBudgetIndexViewModel model)
    {
        await _aIBudgetService.ApplyBudgetSuggestionsAsync(GetCurrentUserId(), model);
        TempData["Success"] = "Đã áp dụng các đề xuất ngân sách được chọn.";
        return RedirectToAction(nameof(Index));
    }
}
