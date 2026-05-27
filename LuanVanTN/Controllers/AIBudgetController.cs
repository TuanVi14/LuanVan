using Microsoft.AspNetCore.Mvc;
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
}
