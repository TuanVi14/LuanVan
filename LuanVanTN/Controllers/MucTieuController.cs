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

        return await _mucTieuService.UpdateAsync(GetCurrentUserId(), model) ? RedirectToAction(nameof(Index)) : NotFound();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NapTien(TraNoFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            await _mucTieuService.AddMoneyAsync(GetCurrentUserId(), model);
        }

        return RedirectToAction(nameof(Details), new { id = model.Noid });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _mucTieuService.DeleteAsync(id, GetCurrentUserId());
        return RedirectToAction(nameof(Index));
    }

    private async Task<MucTieuFormViewModel> BuildFormAsync(MucTieuFormViewModel model)
    {
        model.TaiKhoanOptions = (await _taiKhoanService.GetByUserAsync(GetCurrentUserId()))
            .Select(x => new SelectListItem(x.Tentaikhoan, x.Taikhoanid.ToString()));
        return model;
    }
}
