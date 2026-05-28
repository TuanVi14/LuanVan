using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyTaiChinhCaNhan.Models.ViewModels;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class GiaoDichDinhKyController : AppControllerBase
{
    private readonly GiaoDichDinhKyService _dinhKyService;
    private readonly TaiKhoanService _taiKhoanService;
    private readonly DanhMucService _danhMucService;

    public GiaoDichDinhKyController(GiaoDichDinhKyService dinhKyService, TaiKhoanService taiKhoanService, DanhMucService danhMucService)
    {
        _dinhKyService = dinhKyService;
        _taiKhoanService = taiKhoanService;
        _danhMucService = danhMucService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _dinhKyService.GetByUserAsync(GetCurrentUserId()));
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await _dinhKyService.GetAsync(id, GetCurrentUserId());
        if (item == null)
        {
            return NotFound();
        }

        return View(new GiaoDichDinhKyDetailsViewModel
        {
            DinhKy = item,
            LichSu = await _dinhKyService.GetGeneratedHistoryAsync(item)
        });
    }

    public async Task<IActionResult> Create()
    {
        return View(await BuildFormAsync(new GiaoDichDinhKyFormViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GiaoDichDinhKyFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            await _dinhKyService.CreateAsync(GetCurrentUserId(), model);
            TempData["Success"] = "Đã tạo giao dịch định kỳ.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await BuildFormAsync(model));
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _dinhKyService.GetAsync(id, GetCurrentUserId());
        if (item == null)
        {
            return NotFound();
        }

        return View(await BuildFormAsync(new GiaoDichDinhKyFormViewModel
        {
            Dinhkyid = item.Dinhkyid,
            Taikhoanid = item.Taikhoanid,
            Danhmucid = item.Danhmucid,
            Loaigiaodich = item.Loaigiaodich,
            Sotien = item.Sotien,
            Mota = item.Mota,
            Hinhthucthanhtoan = item.Hinhthucthanhtoan,
            Chuky = item.Chuky,
            Ngaybatdau = item.Ngaybatdau,
            Ngayketthuc = item.Ngayketthuc,
            Ngaythuchientieptheo = item.Ngaythuchientieptheo,
            Trangthai = item.Trangthai
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(GiaoDichDinhKyFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            if (!await _dinhKyService.UpdateAsync(GetCurrentUserId(), model))
            {
                return NotFound();
            }

            TempData["Success"] = "Đã cập nhật giao dịch định kỳ.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await BuildFormAsync(model));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pause(int id)
    {
        await _dinhKyService.SetStatusAsync(id, GetCurrentUserId(), false);
        TempData["Success"] = "Đã tạm dừng giao dịch định kỳ.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        await _dinhKyService.SetStatusAsync(id, GetCurrentUserId(), true);
        TempData["Success"] = "Đã kích hoạt giao dịch định kỳ.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<GiaoDichDinhKyFormViewModel> BuildFormAsync(GiaoDichDinhKyFormViewModel model)
    {
        model.TaiKhoanOptions = (await _taiKhoanService.GetByUserAsync(GetCurrentUserId()))
            .Select(x => new SelectListItem(x.Tentaikhoan, x.Taikhoanid.ToString(), x.Taikhoanid == model.Taikhoanid));
        model.DanhMucOptions = (await _danhMucService.GetByUserAsync(GetCurrentUserId()))
            .Select(x => new SelectListItem($"{x.Tendanhmuc} ({x.Loaidanhmuc})", x.Danhmucid.ToString(), x.Danhmucid == model.Danhmucid));
        model.ChuKyOptions = GetCycleOptions(model.Chuky);
        return model;
    }

    private static IEnumerable<SelectListItem> GetCycleOptions(string selectedCycle)
    {
        var labels = new Dictionary<string, string>
        {
            [AppConstants.GiaoDichDinhKy.HangNgay] = "Hàng ngày",
            [AppConstants.GiaoDichDinhKy.HangTuan] = "Hàng tuần",
            [AppConstants.GiaoDichDinhKy.HaiTuan] = "Hai tuần",
            [AppConstants.GiaoDichDinhKy.HangThang] = "Hàng tháng",
            [AppConstants.GiaoDichDinhKy.HangQuy] = "Hàng quý",
            [AppConstants.GiaoDichDinhKy.HangNam] = "Hàng năm"
        };

        return labels.Select(x => new SelectListItem(x.Value, x.Key, x.Key == selectedCycle));
    }
}
