using Microsoft.AspNetCore.Mvc;
using QuanLyTaiChinhCaNhan.Models.ViewModels;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class DashboardController : AppControllerBase
{
    private readonly BaoCaoService _baoCaoService;

    public DashboardController(BaoCaoService baoCaoService)
    {
        _baoCaoService = baoCaoService;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            return View(await _baoCaoService.GetDashboardAsync(GetCurrentUserId()));
        }
        catch (Exception)
        {
            TempData["Warning"] = "Chưa kết nối được database. Vui lòng cấu hình ConnectionStrings:QLTaiChinh bằng user-secrets hoặc biến môi trường.";
            return View(new DashboardViewModel());
        }
    }
}
