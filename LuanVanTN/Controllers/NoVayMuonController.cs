using Microsoft.AspNetCore.Mvc;
using QuanLyTaiChinhCaNhan.Models.ViewModels;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class NoVayMuonController : AppControllerBase
{
    private readonly NoVayMuonService _noVayMuonService;

    public NoVayMuonController(NoVayMuonService noVayMuonService)
    {
        _noVayMuonService = noVayMuonService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _noVayMuonService.GetByUserAsync(GetCurrentUserId()));
    }

    public async Task<IActionResult> Details(int id)
    {
        var debt = await _noVayMuonService.GetAsync(id, GetCurrentUserId());
        return debt == null ? NotFound() : View(debt);
    }

    public IActionResult Create()
    {
        return View(new NoVayMuonFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NoVayMuonFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _noVayMuonService.CreateAsync(GetCurrentUserId(), model);
        TempData["Success"] = "Đã thêm khoản nợ/vay.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var debt = await _noVayMuonService.GetAsync(id, GetCurrentUserId());
        if (debt == null)
        {
            return NotFound();
        }

        return View(new NoVayMuonFormViewModel
        {
            Noid = debt.Noid,
            Loaino = debt.Loaino,
            Tendoitac = debt.Tendoitac,
            Sodienthoai = debt.Sodienthoai,
            Sotiengoc = debt.Sotiengoc,
            Laisuat = debt.Laisuat,
            Ngayvay = debt.Ngayvay,
            Ngaydaohan = debt.Ngaydaohan,
            Sotiendatra = debt.Sotiendatra,
            Mota = debt.Mota,
            Trangthai = debt.Trangthai
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(NoVayMuonFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!await _noVayMuonService.UpdateAsync(GetCurrentUserId(), model))
        {
            return NotFound();
        }

        TempData["Success"] = "Đã cập nhật khoản nợ/vay.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TraNo(TraNoFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            await _noVayMuonService.AddPaymentAsync(GetCurrentUserId(), model);
            TempData["Success"] = "Đã ghi nhận trả nợ.";
        }

        return RedirectToAction(nameof(Details), new { id = model.Noid });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _noVayMuonService.DeleteAsync(id, GetCurrentUserId());
        TempData["Success"] = "Đã xóa khoản nợ/vay.";
        return RedirectToAction(nameof(Index));
    }
}
