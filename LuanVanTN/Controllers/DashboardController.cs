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

    public async Task<IActionResult> Index(int? thang, int? nam)
    {
        try
        {
            return View(await _baoCaoService.GetDashboardAsync(GetCurrentUserId(), thang, nam));
        }
        catch (Exception)
        {
            TempData["Warning"] = "Chua ket noi duoc database. Vui long cau hinh ConnectionStrings:QLTaiChinh bang user-secrets hoac bien moi truong.";
            return View(new DashboardViewModel());
        }
    }
}
