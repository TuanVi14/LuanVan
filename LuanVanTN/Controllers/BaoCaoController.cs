using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyTaiChinhCaNhan.Models.ViewModels;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class BaoCaoController : AppControllerBase
{
    private readonly BaoCaoService _baoCaoService;
    private readonly TaiKhoanService _taiKhoanService;
    private readonly DanhMucService _danhMucService;

    public BaoCaoController(BaoCaoService baoCaoService, TaiKhoanService taiKhoanService, DanhMucService danhMucService)
    {
        _baoCaoService = baoCaoService;
        _taiKhoanService = taiKhoanService;
        _danhMucService = danhMucService;
    }

    public async Task<IActionResult> Index(BaoCaoFilterViewModel filter)
    {
        await BuildOptionsAsync(filter);
        return View(await _baoCaoService.GetReportAsync(GetCurrentUserId(), filter));
    }

    public async Task<IActionResult> ExportExcel(BaoCaoFilterViewModel filter)
    {
        filter.Page = 1;
        filter.PageSize = 100;
        var report = await _baoCaoService.GetReportAsync(GetCurrentUserId(), filter);
        var content = _baoCaoService.ExportExcel(report);
        var fileName = $"Bao-cao-giao-dich-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
        return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    public async Task<IActionResult> ExportPdf(BaoCaoFilterViewModel filter)
    {
        filter.Page = 1;
        filter.PageSize = 100;
        var report = await _baoCaoService.GetReportAsync(GetCurrentUserId(), filter);
        var content = _baoCaoService.ExportPdf(report);
        var fileName = $"Bao-cao-giao-dich-{DateTime.Now:yyyyMMddHHmmss}.pdf";
        return File(content, "application/pdf", fileName);
    }

    private async Task BuildOptionsAsync(BaoCaoFilterViewModel filter)
    {
        filter.TaiKhoanOptions = (await _taiKhoanService.GetByUserAsync(GetCurrentUserId()))
            .Select(x => new SelectListItem(x.Tentaikhoan, x.Taikhoanid.ToString(), x.Taikhoanid == filter.TaiKhoanId));
        filter.DanhMucOptions = (await _danhMucService.GetByUserAsync(GetCurrentUserId()))
            .Select(x => new SelectListItem($"{x.Tendanhmuc} ({x.Loaidanhmuc})", x.Danhmucid.ToString(), x.Danhmucid == filter.DanhMucId));
    }
}
