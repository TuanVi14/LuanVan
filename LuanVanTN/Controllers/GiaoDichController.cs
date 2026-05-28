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
            DanhMucOptions = await GetCategoryOptionsAsync(),
            NhanTuOptions = await GetTagOptionsAsync(filter.NhanTuId)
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
            TempData["Success"] = "Đã thêm giao dịch.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException)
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
            Ghichu = transaction.Ghichu,
            Nhantuids = transaction.GiaodichNhantus.Select(x => x.Nhantuid).ToList()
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
            if (!await _giaoDichService.UpdateAsync(GetCurrentUserId(), model))
            {
                return NotFound();
            }

            TempData["Success"] = "Đã cập nhật giao dịch.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await BuildFormAsync(model));
        }
    }

    public async Task<IActionResult> DownloadFile(int id)
    {
        var file = await _giaoDichService.GetAttachmentAsync(GetCurrentUserId(), id);
        if (file == null)
        {
            return NotFound();
        }

        var physicalPath = _giaoDichService.GetPhysicalPath(file.Duongdanluutru);
        if (!System.IO.File.Exists(physicalPath))
        {
            TempData["Error"] = "File dinh kem khong con ton tai tren may chu.";
            return RedirectToAction(nameof(Details), new { id = file.Giaodichid });
        }

        return PhysicalFile(physicalPath, file.Loaifile, file.Tenfilegoc);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFile(int id)
    {
        var file = await _giaoDichService.GetAttachmentAsync(GetCurrentUserId(), id);
        if (file == null)
        {
            TempData["Error"] = "Khong tim thay file dinh kem.";
            return RedirectToAction(nameof(Index));
        }

        var transactionId = file.Giaodichid;
        await _giaoDichService.DeleteAttachmentAsync(GetCurrentUserId(), id);
        TempData["Success"] = "Da xoa file dinh kem.";
        return RedirectToAction(nameof(Details), new { id = transactionId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        await _giaoDichService.DeleteAsync(id, GetCurrentUserId());
        TempData["Success"] = "Đã xóa giao dịch.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<GiaoDichFormViewModel> BuildFormAsync(GiaoDichFormViewModel model)
    {
        model.TaiKhoanOptions = await GetAccountOptionsAsync();
        model.DanhMucOptions = await GetCategoryOptionsAsync();
        model.NhanTuOptions = await GetTagOptionsAsync(null, model.Nhantuids);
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

    private async Task<IEnumerable<SelectListItem>> GetTagOptionsAsync(int? selectedId = null, IEnumerable<int>? selectedIds = null)
    {
        var selected = selectedIds?.ToHashSet() ?? [];
        return (await _giaoDichService.GetTagsAsync(GetCurrentUserId()))
            .Select(x => new SelectListItem(x.Tennhantu, x.Nhantuid.ToString(), selectedId == x.Nhantuid || selected.Contains(x.Nhantuid)));
    }
}
