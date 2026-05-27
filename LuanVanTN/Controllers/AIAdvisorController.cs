using Microsoft.AspNetCore.Mvc;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class AIAdvisorController : AppControllerBase
{
    private readonly AIAdvisorService _aIAdvisorService;

    public AIAdvisorController(AIAdvisorService aIAdvisorService)
    {
        _aIAdvisorService = aIAdvisorService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _aIAdvisorService.GetCurrentAsync(GetCurrentUserId()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate()
    {
        await _aIAdvisorService.GenerateFallbackAsync(GetCurrentUserId());
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Feedback(int id, short value)
    {
        return RedirectToAction(nameof(Index));
    }
}
