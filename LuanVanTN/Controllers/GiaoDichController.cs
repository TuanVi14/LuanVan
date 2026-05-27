using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyTaiChinhCaNhan.Models.ViewModels;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class GiaoDichController : AppControllerBase
{
    private readonly GiaoDichService _giaoDichService;
    private readonly TaiKhoanService _taiKhoanService;
    private readonly DanhMucService _danhMucService;

    public GiaoDichController(GiaoDichService giaoDichService, TaiKhoanService taiKhoanService, DanhMucService danhMucService)
    {
        _giaoDichService = giaoDichService;
        _taiKhoanService = taiKhoanService;
        _danhMucService = danhMucService;
    }

    public async Task<IActionResult> Index(GiaoDichFilterViewModel filter)
    {
        return View(new GiaoDichIndexViewModel
        {
            Filter = filter,
            Items = await _giaoDichService.GetListAsync(GetCurrentUserId(), filter),
            TaiKhoanOptions = await GetAccountOptionsAsync(),
            DanhMucOptions = await GetCategoryOptionsAsync()
        });
    }

    public async Task<IActionResult> Details(long id)
    {
        var transaction = await _giaoDichService.GetAsync(id, GetCurrentUserId());
        return transaction == null ? NotFound() : View(transaction);
    }

    public async Task<IActionResult> Create()
    {
        return View(await BuildFormAsync(new GiaoDichFormViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GiaoDichFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            await _giaoDichService.CreateAsync(GetCurrentUserId(), model);
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await BuildFormAsync(model));
        }
    }

    public async Task<IActionResult> Edit(long id)
    {
        var transaction = await _giaoDichService.GetAsync(id, GetCurrentUserId());
        if (transaction == null)
        {
            return NotFound();
        }

        return View(await BuildFormAsync(new GiaoDichFormViewModel
        {
            Giaodichid = transaction.Giaodichid,
            Taikhoanid = transaction.Taikhoanid,
            Taikhoannhanid = transaction.Taikhoannhanid,
            Danhmucid = transaction.Danhmucid,
            Loaigiaodich = transaction.Loaigiaodich,
            Sotien = transaction.Sotien,
            Ngaygiaodich = transaction.Ngaygiaodich,
            Giogiaodich = transaction.Giogiaodich,
            Mota = transaction.Mota,
            Hinhthucthanhtoan = transaction.Hinhthucthanhtoan,
            Vitri = transaction.Vitri,
            Ghichu = transaction.Ghichu
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(GiaoDichFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        try
        {
            return await _giaoDichService.UpdateAsync(GetCurrentUserId(), model) ? RedirectToAction(nameof(Index)) : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await BuildFormAsync(model));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        await _giaoDichService.DeleteAsync(id, GetCurrentUserId());
        return RedirectToAction(nameof(Index));
    }

    private async Task<GiaoDichFormViewModel> BuildFormAsync(GiaoDichFormViewModel model)
    {
        model.TaiKhoanOptions = await GetAccountOptionsAsync();
        model.DanhMucOptions = await GetCategoryOptionsAsync();
        return model;
    }

    private async Task<IEnumerable<SelectListItem>> GetAccountOptionsAsync()
    {
        return (await _taiKhoanService.GetByUserAsync(GetCurrentUserId()))
            .Select(x => new SelectListItem(x.Tentaikhoan, x.Taikhoanid.ToString()));
    }

    private async Task<IEnumerable<SelectListItem>> GetCategoryOptionsAsync()
    {
        return (await _danhMucService.GetByUserAsync(GetCurrentUserId()))
            .Select(x => new SelectListItem($"{x.Tendanhmuc} ({x.Loaidanhmuc})", x.Danhmucid.ToString()));
    }
}
