using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class TaiKhoanService
{
    private readonly QuanLyTaiChinhDbContext _dbContext;

    public TaiKhoanService(QuanLyTaiChinhDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Taikhoan>> GetByUserAsync(int userId, bool includeInactive = false)
    {
        return _dbContext.Taikhoans
            .Where(x => x.Nguoidungid == userId && (includeInactive || x.Trangthai))
            .OrderBy(x => x.Tentaikhoan)
            .ToListAsync();
    }

    public Task<Taikhoan?> GetAsync(int id, int userId)
    {
        return _dbContext.Taikhoans.FirstOrDefaultAsync(x => x.Taikhoanid == id && x.Nguoidungid == userId);
    }

    public async Task<decimal> GetTotalBalanceAsync(int userId)
    {
        return await _dbContext.Taikhoans
            .Where(x => x.Nguoidungid == userId && x.Trangthai && x.Tinhvaotongtai)
            .SumAsync(x => x.Sodu);
    }

    public async Task<Taikhoan> CreateAsync(int userId, TaiKhoanFormViewModel model)
    {
        ValidateAccountType(model.Loaitaikhoan);

        var account = new Taikhoan
        {
            Nguoidungid = userId,
            Tentaikhoan = model.Tentaikhoan.Trim(),
            Loaitaikhoan = model.Loaitaikhoan,
            Sodubandau = model.Sodubandau,
            Sodu = model.Sodubandau,
            Hanmuctindung = model.Hanmuctindung,
            Ngaysaoke = model.Ngaysaoke,
            Tennganhang = model.Tennganhang,
            Sotaikhoan = model.Sotaikhoan,
            Tinhvaotongtai = model.Tinhvaotongtai,
            Trangthai = model.Trangthai,
            Ngaytao = DateTime.Now,
            Ngaycapnhat = DateTime.Now
        };

        _dbContext.Taikhoans.Add(account);
        await _dbContext.SaveChangesAsync();
        return account;
    }

    public async Task<bool> UpdateAsync(int userId, TaiKhoanFormViewModel model)
    {
        ValidateAccountType(model.Loaitaikhoan);

        if (model.Taikhoanid is null)
        {
            return false;
        }

        var account = await GetAsync(model.Taikhoanid.Value, userId);
        if (account == null)
        {
            return false;
        }

        account.Tentaikhoan = model.Tentaikhoan.Trim();
        account.Loaitaikhoan = model.Loaitaikhoan;
        account.Hanmuctindung = model.Hanmuctindung;
        account.Ngaysaoke = model.Ngaysaoke;
        account.Tennganhang = model.Tennganhang;
        account.Sotaikhoan = model.Sotaikhoan;
        account.Tinhvaotongtai = model.Tinhvaotongtai;
        account.Trangthai = model.Trangthai;
        account.Ngaycapnhat = DateTime.Now;

        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeactivateAsync(int id, int userId)
    {
        return await SetStatusAsync(id, userId, false);
    }

    public async Task<bool> ActivateAsync(int id, int userId)
    {
        return await SetStatusAsync(id, userId, true);
    }

    private async Task<bool> SetStatusAsync(int id, int userId, bool isActive)
    {
        var account = await GetAsync(id, userId);
        if (account == null)
        {
            return false;
        }

        account.Trangthai = isActive;
        account.Ngaycapnhat = DateTime.Now;
        await _dbContext.SaveChangesAsync();
        return true;
    }

    private static void ValidateAccountType(string type)
    {
        if (!AppConstants.TaiKhoan.All.Contains(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "LoaiTaiKhoan khong khop CHECK constraint.");
        }
    }
}
