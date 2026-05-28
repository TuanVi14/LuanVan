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

    public async Task<IActionResult> Details(int id)
    {
        var category = await _danhMucService.GetAsync(id, GetCurrentUserId());
        return category == null ? NotFound() : View(category);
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
        TempData["Success"] = "Đã thêm danh mục.";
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

        if (!await _danhMucService.UpdateAsync(GetCurrentUserId(), model))
        {
            return NotFound();
        }

        TempData["Success"] = "Đã cập nhật danh mục.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _danhMucService.DeactivateAsync(id, GetCurrentUserId());
        TempData["Success"] = "Đã khóa danh mục.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        await _danhMucService.ActivateAsync(id, GetCurrentUserId());
        TempData["Success"] = "Đã kích hoạt danh mục.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<DanhMucFormViewModel> BuildFormAsync(DanhMucFormViewModel model)
    {
        var categories = await _danhMucService.GetByUserAsync(GetCurrentUserId(), model.Loaidanhmuc);
        model.DanhMucChaOptions = categories
            .Where(x => x.Danhmucid != model.Danhmucid && x.Danhmucchaid == null)
            .Select(x => new SelectListItem(x.Tendanhmuc, x.Danhmucid.ToString()));
        return model;
    }
}
