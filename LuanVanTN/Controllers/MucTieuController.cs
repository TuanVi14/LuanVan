using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyTaiChinhCaNhan.Models.ViewModels;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class MucTieuController : AppControllerBase
{
    private readonly MucTieuService _mucTieuService;
    private readonly TaiKhoanService _taiKhoanService;

    public MucTieuController(MucTieuService mucTieuService, TaiKhoanService taiKhoanService)
    {
        _mucTieuService = mucTieuService;
        _taiKhoanService = taiKhoanService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _mucTieuService.GetByUserAsync(GetCurrentUserId()));
    }

    public async Task<IActionResult> Details(int id)
    {
        var goal = await _mucTieuService.GetAsync(id, GetCurrentUserId());
        return goal == null ? NotFound() : View(goal);
    }

    public async Task<IActionResult> Create()
    {
        return View(await BuildFormAsync(new MucTieuFormViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MucTieuFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        await _mucTieuService.CreateAsync(GetCurrentUserId(), model);
        TempData["Success"] = "Đã thêm mục tiêu.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var goal = await _mucTieuService.GetAsync(id, GetCurrentUserId());
        if (goal == null)
        {
            return NotFound();
        }

        return View(await BuildFormAsync(new MucTieuFormViewModel
        {
            Muctieuid = goal.Muctieuid,
            Tenmuctieu = goal.Tenmuctieu,
            Mota = goal.Mota,
            Sotienmuctieu = goal.Sotienmuctieu,
            Sotienhientai = goal.Sotienhientai,
            Taikhoanlienketid = goal.Taikhoanlienketid,
            Ngaybatdau = goal.Ngaybatdau,
            Ngaymuctieu = goal.Ngaymuctieu,
            Loaimuctieu = goal.Loaimuctieu,
            Trangthai = goal.Trangthai
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MucTieuFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        if (!await _mucTieuService.UpdateAsync(GetCurrentUserId(), model))
        {
            return NotFound();
        }

        TempData["Success"] = "Đã cập nhật mục tiêu.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NapTien(NapMucTieuFormViewModel model)
    {
        return await SaveGoalEntryAsync(model, isWithdraw: false);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Nap(NapMucTieuFormViewModel model)
    {
        return await SaveGoalEntryAsync(model, isWithdraw: false);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rut(NapMucTieuFormViewModel model)
    {
        return await SaveGoalEntryAsync(model, isWithdraw: true);
    }

    private async Task<IActionResult> SaveGoalEntryAsync(NapMucTieuFormViewModel model, bool isWithdraw)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Vui long nhap so tien va ngay ghi nhan hop le.";
            return RedirectToAction(nameof(Details), new { id = model.Muctieuid });
        }

        try
        {
            if (isWithdraw)
            {
                await _mucTieuService.WithdrawAsync(GetCurrentUserId(), model);
                TempData["Success"] = "Da rut tien khoi muc tieu.";
            }
            else
            {
                await _mucTieuService.AddContributionAsync(GetCurrentUserId(), model);
                TempData["Success"] = "Da nap tien vao muc tieu.";
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id = model.Muctieuid });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _mucTieuService.DeleteAsync(id, GetCurrentUserId());
        TempData["Success"] = "Đã xóa mục tiêu.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<MucTieuFormViewModel> BuildFormAsync(MucTieuFormViewModel model)
    {
        model.TaiKhoanOptions = (await _taiKhoanService.GetByUserAsync(GetCurrentUserId()))
            .Select(x => new SelectListItem(x.Tentaikhoan, x.Taikhoanid.ToString()));
        model.LoaiMucTieuOptions =
        [
            new SelectListItem("Tiết kiệm", AppConstants.MucTieu.TietKiem),
            new SelectListItem("Mua sắm", AppConstants.MucTieu.MuaSam),
            new SelectListItem("Du lịch", AppConstants.MucTieu.DuLich),
            new SelectListItem("Khẩn cấp", AppConstants.MucTieu.KhanCap),
            new SelectListItem("Khác", AppConstants.MucTieu.Khac)
        ];
        return model;
    }
}
