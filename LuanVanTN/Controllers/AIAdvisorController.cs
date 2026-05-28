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
        await _aIAdvisorService.GenerateAsync(GetCurrentUserId());
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Feedback(int khuyenNghiID, short feedback, string? ghiChu)
    {
        try
        {
            var saved = await _aIAdvisorService.SaveFeedbackAsync(GetCurrentUserId(), khuyenNghiID, feedback, ghiChu);
            if (WantsJson())
            {
                return Json(new { success = saved });
            }

            TempData[saved ? "Success" : "Error"] = saved ? "Da ghi nhan phan hoi." : "Khong tim thay khuyen nghi.";
        }
        catch (ArgumentOutOfRangeException ex)
        {
            if (WantsJson())
            {
                return BadRequest(new { success = false, message = ex.Message });
            }

            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private bool WantsJson()
    {
        return Request.Headers.Accept.Any(x => x?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true) ||
               Request.Headers.XRequestedWith == "XMLHttpRequest";
    }
}
