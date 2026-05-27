using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyTaiChinhCaNhan.Models.ViewModels;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class DanhMucController : AppControllerBase
{
    private readonly DanhMucService _danhMucService;

    public DanhMucController(DanhMucService danhMucService)
    {
        _danhMucService = danhMucService;
    }

    public async Task<IActionResult> Index(string? loai)
    {
        return View(await _danhMucService.GetByUserAsync(GetCurrentUserId(), loai, true));
    }

    public async Task<IActionResult> Create()
    {
        return View(await BuildFormAsync(new DanhMucFormViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DanhMucFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        await _danhMucService.CreateAsync(GetCurrentUserId(), model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await _danhMucService.GetAsync(id, GetCurrentUserId());
        if (category == null || category.Nguoidungid == null)
        {
            return NotFound();
        }

        return View(await BuildFormAsync(new DanhMucFormViewModel
        {
            Danhmucid = category.Danhmucid,
            Tendanhmuc = category.Tendanhmuc,
            Loaidanhmuc = category.Loaidanhmuc,
            Danhmucchaid = category.Danhmucchaid,
            Trangthai = category.Trangthai
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DanhMucFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        return await _danhMucService.UpdateAsync(GetCurrentUserId(), model) ? RedirectToAction(nameof(Index)) : NotFound();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _danhMucService.DeactivateAsync(id, GetCurrentUserId());
        return RedirectToAction(nameof(Index));
    }

    private async Task<DanhMucFormViewModel> BuildFormAsync(DanhMucFormViewModel model)
    {
        var categories = await _danhMucService.GetByUserAsync(GetCurrentUserId());
        model.DanhMucChaOptions = categories
            .Where(x => x.Danhmucid != model.Danhmucid)
            .Select(x => new SelectListItem(x.Tendanhmuc, x.Danhmucid.ToString()));
        return model;
    }
}
