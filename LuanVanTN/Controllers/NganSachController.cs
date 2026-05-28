using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyTaiChinhCaNhan;
using QuanLyTaiChinhCaNhan.Models.ViewModels;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class NganSachController : AppControllerBase
{
    private readonly NganSachService _nganSachService;
    private readonly DanhMucService _danhMucService;

    public NganSachController(NganSachService nganSachService, DanhMucService danhMucService)
    {
        _nganSachService = nganSachService;
        _danhMucService = danhMucService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _nganSachService.GetListAsync(GetCurrentUserId()));
    }

    public async Task<IActionResult> Create()
    {
        return View(await BuildFormAsync(new NganSachFormViewModel()));
    }

    public async Task<IActionResult> Details(int id)
    {
        var budget = await _nganSachService.GetAsync(id, GetCurrentUserId());
        return budget == null ? NotFound() : View(budget);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NganSachFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        await _nganSachService.UpsertAsync(GetCurrentUserId(), model);
        TempData["Success"] = "Đã lưu ngân sách.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var budget = await _nganSachService.GetAsync(id, GetCurrentUserId());
        if (budget == null)
        {
            return NotFound();
        }

        return View(await BuildFormAsync(new NganSachFormViewModel
        {
            Ngansachid = budget.Ngansachid,
            Danhmucid = budget.Danhmucid,
            Sotiengioihan = budget.Sotiengioihan,
            Thang = budget.Thang,
            Nam = budget.Nam,
            Ghichu = budget.Ghichu
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(NganSachFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        await _nganSachService.UpsertAsync(GetCurrentUserId(), model);
        TempData["Success"] = "Đã cập nhật ngân sách.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _nganSachService.DeleteAsync(id, GetCurrentUserId());
        TempData["Success"] = "Đã xóa ngân sách.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<NganSachFormViewModel> BuildFormAsync(NganSachFormViewModel model)
    {
        model.DanhMucOptions = (await _danhMucService.GetByUserAsync(GetCurrentUserId(), AppConstants.GiaoDich.Chi))
            .Select(x => new SelectListItem(x.Tendanhmuc, x.Danhmucid.ToString()));
        return model;
    }
}
