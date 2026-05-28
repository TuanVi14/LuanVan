using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class NganSachService
{
    private readonly QuanLyTaiChinhDbContext _dbContext;

    public NganSachService(QuanLyTaiChinhDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<NganSachListItemViewModel>> GetListAsync(int userId, short? month = null, short? year = null)
    {
        var query = _dbContext.Ngansaches
            .Include(x => x.Danhmuc)
            .Where(x => x.Nguoidungid == userId);

        if (month.HasValue)
        {
            query = query.Where(x => x.Thang == month.Value);
        }

        if (year.HasValue)
        {
            query = query.Where(x => x.Nam == year.Value);
        }

        return await query
            .OrderByDescending(x => x.Nam)
            .ThenByDescending(x => x.Thang)
            .ThenBy(x => x.Danhmuc.Tendanhmuc)
            .Select(x => new NganSachListItemViewModel
            {
                Ngansachid = x.Ngansachid,
                Tendanhmuc = x.Danhmuc.Tendanhmuc,
                Thang = x.Thang,
                Nam = x.Nam,
                Sotiengioihan = x.Sotiengioihan,
                Sotiendachitieu = x.Sotiendachitieu,
                PhantramSudung = x.Sotiengioihan == 0 ? 0 : Math.Round(x.Sotiendachitieu / x.Sotiengioihan * 100, 1),
                Trangthai = x.Sotiendachitieu >= x.Sotiengioihan
                    ? AppConstants.NganSach.VuotNganSach
                    : x.Sotiendachitieu >= x.Sotiengioihan * 0.8m
                        ? AppConstants.NganSach.SapVuot
                        : AppConstants.NganSach.BinhThuong
            })
            .ToListAsync();
    }

    public Task<Ngansach?> GetAsync(int id, int userId)
    {
        return _dbContext.Ngansaches.Include(x => x.Danhmuc).FirstOrDefaultAsync(x => x.Ngansachid == id && x.Nguoidungid == userId);
    }

    public async Task<Ngansach> UpsertAsync(int userId, NganSachFormViewModel model)
    {
        var budget = await _dbContext.Ngansaches.FirstOrDefaultAsync(x =>
            x.Nguoidungid == userId &&
            x.Danhmucid == model.Danhmucid &&
            x.Thang == model.Thang &&
            x.Nam == model.Nam);

        if (budget == null)
        {
            budget = new Ngansach
            {
                Nguoidungid = userId,
                Danhmucid = model.Danhmucid,
                Thang = model.Thang,
                Nam = model.Nam,
                Sotiendachitieu = 0,
                Ngaytao = DateTime.Now
            };
            _dbContext.Ngansaches.Add(budget);
        }

        budget.Sotiengioihan = model.Sotiengioihan;
        budget.Ghichu = model.Ghichu;
        budget.Ngaycapnhat = DateTime.Now;
        await _dbContext.SaveChangesAsync();
        return budget;
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var budget = await GetAsync(id, userId);
        if (budget == null)
        {
            return false;
        }

        _dbContext.Ngansaches.Remove(budget);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}
