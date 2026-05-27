using Microsoft.AspNetCore.Mvc;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class ThongBaoController : AppControllerBase
{
    private readonly ThongBaoService _thongBaoService;

    public ThongBaoController(ThongBaoService thongBaoService)
    {
        _thongBaoService = thongBaoService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _thongBaoService.GetByUserAsync(GetCurrentUserId()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        await _thongBaoService.MarkAsReadAsync(id, GetCurrentUserId());
        return RedirectToAction(nameof(Index));
    }
}
