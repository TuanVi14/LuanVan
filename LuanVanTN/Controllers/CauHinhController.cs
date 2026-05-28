using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class CauHinhController : AppControllerBase
{
    private readonly QuanLyTaiChinhDbContext _dbContext;

    public CauHinhController(QuanLyTaiChinhDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IActionResult> Index()
    {
        var config = await GetOrCreateConfigAsync(GetCurrentUserId());
        return View(ToViewModel(config));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CauHinhNguoiDungViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var config = await GetOrCreateConfigAsync(GetCurrentUserId());
        config.Batthongbao = model.BatThongBao;
        config.Batthongbaoai = model.BatThongBaoAI;
        config.Tudongphanloai = model.TuDongPhanLoai;
        config.Hienthisoduam = model.HienThiSoDuAm;
        config.Ngaybatdautuan = model.NgayBatDauTuan;
        config.Ngaybatdauthang = model.NgayBatDauThang;
        config.Ngaycapnhat = DateTime.Now;

        await _dbContext.SaveChangesAsync();
        TempData["Success"] = "Da luu cau hinh.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<Cauhinhnguoidung> GetOrCreateConfigAsync(int userId)
    {
        var config = await _dbContext.Cauhinhnguoidungs.FirstOrDefaultAsync(x => x.Nguoidungid == userId);
        if (config != null)
        {
            return config;
        }

        config = new Cauhinhnguoidung
        {
            Nguoidungid = userId,
            Ngaybatdautuan = 2,
            Ngaybatdauthang = 1,
            Hienthisoduam = true,
            Tudongphanloai = true,
            Batthongbao = true,
            Batthongbaoai = true,
            Giatrimorong = "{}",
            Ngaytao = DateTime.Now,
            Ngaycapnhat = DateTime.Now
        };

        _dbContext.Cauhinhnguoidungs.Add(config);
        await _dbContext.SaveChangesAsync();
        return config;
    }

    private static CauHinhNguoiDungViewModel ToViewModel(Cauhinhnguoidung config)
    {
        return new CauHinhNguoiDungViewModel
        {
            Cauhinhid = config.Cauhinhid,
            BatThongBao = config.Batthongbao,
            BatThongBaoAI = config.Batthongbaoai,
            TuDongPhanLoai = config.Tudongphanloai,
            HienThiSoDuAm = config.Hienthisoduam,
            NgayBatDauTuan = config.Ngaybatdautuan,
            NgayBatDauThang = config.Ngaybatdauthang
        };
    }
}
