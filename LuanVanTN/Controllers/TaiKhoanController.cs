using Microsoft.AspNetCore.Mvc;
using QuanLyTaiChinhCaNhan.Models.ViewModels;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class TaiKhoanController : AppControllerBase
{
    private readonly TaiKhoanService _taiKhoanService;

    public TaiKhoanController(TaiKhoanService taiKhoanService)
    {
        _taiKhoanService = taiKhoanService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _taiKhoanService.GetByUserAsync(GetCurrentUserId(), true));
    }

    public async Task<IActionResult> Details(int id)
    {
        var account = await _taiKhoanService.GetAsync(id, GetCurrentUserId());
        return account == null ? NotFound() : View(account);
    }

    public IActionResult Create()
    {
        return View(new TaiKhoanFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaiKhoanFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _taiKhoanService.CreateAsync(GetCurrentUserId(), model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var account = await _taiKhoanService.GetAsync(id, GetCurrentUserId());
        if (account == null)
        {
            return NotFound();
        }

        return View(new TaiKhoanFormViewModel
        {
            Taikhoanid = account.Taikhoanid,
            Tentaikhoan = account.Tentaikhoan,
            Loaitaikhoan = account.Loaitaikhoan,
            Sodubandau = account.Sodubandau,
            Hanmuctindung = account.Hanmuctindung,
            Ngaysaoke = account.Ngaysaoke,
            Tennganhang = account.Tennganhang,
            Sotaikhoan = account.Sotaikhoan,
            Tinhvaotongtai = account.Tinhvaotongtai,
            Trangthai = account.Trangthai
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TaiKhoanFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        return await _taiKhoanService.UpdateAsync(GetCurrentUserId(), model) ? RedirectToAction(nameof(Index)) : NotFound();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _taiKhoanService.DeactivateAsync(id, GetCurrentUserId());
        return RedirectToAction(nameof(Index));
    }
}
