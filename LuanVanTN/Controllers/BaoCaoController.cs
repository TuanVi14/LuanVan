using Microsoft.AspNetCore.Mvc;
using QuanLyTaiChinhCaNhan.Models.ViewModels;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class BaoCaoController : AppControllerBase
{
    private readonly BaoCaoService _baoCaoService;

    public BaoCaoController(BaoCaoService baoCaoService)
    {
        _baoCaoService = baoCaoService;
    }

    public async Task<IActionResult> Index(BaoCaoFilterViewModel filter)
    {
        ViewBag.Report = await _baoCaoService.GetReportAsync(GetCurrentUserId(), filter);
        return View(filter);
    }

    public IActionResult ExportExcel(BaoCaoFilterViewModel filter)
    {
        return Content("TODO: Export Excel sẽ được bổ sung bằng ClosedXML hoặc CSV.");
    }
}
