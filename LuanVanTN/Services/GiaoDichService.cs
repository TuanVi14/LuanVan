using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class GiaoDichService
{
    private readonly QuanLyTaiChinhDbContext _dbContext;

    public GiaoDichService(QuanLyTaiChinhDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<GiaoDichListItemViewModel>> GetListAsync(int userId, GiaoDichFilterViewModel filter)
    {
        var query = _dbContext.Giaodiches
            .Include(x => x.Taikhoan)
            .Include(x => x.Taikhoannhan)
            .Include(x => x.Danhmuc)
            .Where(x => x.Nguoidungid == userId);

        if (filter.TuNgay.HasValue)
        {
            query = query.Where(x => x.Ngaygiaodich >= filter.TuNgay.Value);
        }

        if (filter.DenNgay.HasValue)
        {
            query = query.Where(x => x.Ngaygiaodich <= filter.DenNgay.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.LoaiGiaoDich))
        {
            query = query.Where(x => x.Loaigiaodich == filter.LoaiGiaoDich);
        }

        if (filter.TaiKhoanId.HasValue)
        {
            query = query.Where(x => x.Taikhoanid == filter.TaiKhoanId.Value);
        }

        if (filter.DanhMucId.HasValue)
        {
            query = query.Where(x => x.Danhmucid == filter.DanhMucId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.TuKhoa))
        {
            var keyword = filter.TuKhoa.Trim().ToLower();
            query = query.Where(x => (x.Mota != null && x.Mota.ToLower().Contains(keyword)) ||
                                     (x.Ghichu != null && x.Ghichu.ToLower().Contains(keyword)));
        }

        return await query
            .OrderByDescending(x => x.Ngaygiaodich)
            .ThenByDescending(x => x.Giogiaodich)
            .Select(x => new GiaoDichListItemViewModel
            {
                Giaodichid = x.Giaodichid,
                Ngaygiaodich = x.Ngaygiaodich,
                Giogiaodich = x.Giogiaodich,
                Loaigiaodich = x.Loaigiaodich,
                Sotien = x.Sotien,
                Mota = x.Mota,
                Tentaikhoan = x.Taikhoan.Tentaikhoan,
                Tentaikhoannhan = x.Taikhoannhan != null ? x.Taikhoannhan.Tentaikhoan : null,
                Tendanhmuc = x.Danhmuc.Tendanhmuc
            })
            .ToListAsync();
    }

    public Task<Giaodich?> GetAsync(long id, int userId)
    {
        return _dbContext.Giaodiches
            .Include(x => x.Taikhoan)
            .Include(x => x.Taikhoannhan)
            .Include(x => x.Danhmuc)
            .FirstOrDefaultAsync(x => x.Giaodichid == id && x.Nguoidungid == userId);
    }

    public async Task<Giaodich> CreateAsync(int userId, GiaoDichFormViewModel model)
    {
        await ValidateTransactionAsync(userId, model);

        var transaction = new Giaodich
        {
            Nguoidungid = userId,
            Taikhoanid = model.Taikhoanid,
            Taikhoannhanid = model.Taikhoannhanid,
            Danhmucid = model.Danhmucid,
            Loaigiaodich = model.Loaigiaodich,
            Sotien = model.Sotien,
            Ngaygiaodich = model.Ngaygiaodich,
            Giogiaodich = model.Giogiaodich,
            Mota = model.Mota,
            Hinhthucthanhtoan = model.Hinhthucthanhtoan,
            Vitri = model.Vitri,
            Ghichu = model.Ghichu,
            Nguondulieu = "ThuCong",
            Ngaytao = DateTime.Now,
            Ngaycapnhat = DateTime.Now
        };

        _dbContext.Giaodiches.Add(transaction);
        await _dbContext.SaveChangesAsync();
        return transaction;
    }

    public async Task<bool> UpdateAsync(int userId, GiaoDichFormViewModel model)
    {
        if (model.Giaodichid is null)
        {
            return false;
        }

        await ValidateTransactionAsync(userId, model);
        var transaction = await _dbContext.Giaodiches.FirstOrDefaultAsync(x => x.Giaodichid == model.Giaodichid && x.Nguoidungid == userId);
        if (transaction == null)
        {
            return false;
        }

        transaction.Taikhoanid = model.Taikhoanid;
        transaction.Taikhoannhanid = model.Taikhoannhanid;
        transaction.Danhmucid = model.Danhmucid;
        transaction.Loaigiaodich = model.Loaigiaodich;
        transaction.Sotien = model.Sotien;
        transaction.Ngaygiaodich = model.Ngaygiaodich;
        transaction.Giogiaodich = model.Giogiaodich;
        transaction.Mota = model.Mota;
        transaction.Hinhthucthanhtoan = model.Hinhthucthanhtoan;
        transaction.Vitri = model.Vitri;
        transaction.Ghichu = model.Ghichu;
        transaction.Ngaycapnhat = DateTime.Now;

        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(long id, int userId)
    {
        var transaction = await _dbContext.Giaodiches.FirstOrDefaultAsync(x => x.Giaodichid == id && x.Nguoidungid == userId);
        if (transaction == null)
        {
            return false;
        }

        _dbContext.Giaodiches.Remove(transaction);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    private async Task ValidateTransactionAsync(int userId, GiaoDichFormViewModel model)
    {
        var ownsAccount = await _dbContext.Taikhoans.AnyAsync(x => x.Taikhoanid == model.Taikhoanid && x.Nguoidungid == userId && x.Trangthai);
        if (!ownsAccount)
        {
            throw new InvalidOperationException("Tài khoản không hợp lệ.");
        }

        var validCategory = await _dbContext.Danhmucs.AnyAsync(x => x.Danhmucid == model.Danhmucid && (x.Nguoidungid == userId || x.Nguoidungid == null) && x.Trangthai);
        if (!validCategory)
        {
            throw new InvalidOperationException("Danh mục không hợp lệ.");
        }

        if (model.Loaigiaodich == "ChuyenKhoan")
        {
            if (!model.Taikhoannhanid.HasValue || model.Taikhoannhanid.Value == model.Taikhoanid)
            {
                throw new InvalidOperationException("Chuyển khoản cần tài khoản nhận khác tài khoản nguồn.");
            }

            var ownsTarget = await _dbContext.Taikhoans.AnyAsync(x => x.Taikhoanid == model.Taikhoannhanid && x.Nguoidungid == userId && x.Trangthai);
            if (!ownsTarget)
            {
                throw new InvalidOperationException("Tài khoản nhận không hợp lệ.");
            }
        }
    }
}
