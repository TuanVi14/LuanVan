using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class GiaoDichDinhKyService
{
    private readonly QuanLyTaiChinhDbContext _dbContext;

    public GiaoDichDinhKyService(QuanLyTaiChinhDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Giaodichdinhky>> GetByUserAsync(int userId)
    {
        return _dbContext.Giaodichdinhkies
            .Include(x => x.Taikhoan)
            .Include(x => x.Danhmuc)
            .Where(x => x.Nguoidungid == userId)
            .OrderByDescending(x => x.Trangthai)
            .ThenBy(x => x.Ngaythuchientieptheo)
            .ThenBy(x => x.Mota)
            .ToListAsync();
    }

    public Task<Giaodichdinhky?> GetAsync(int id, int userId)
    {
        return _dbContext.Giaodichdinhkies
            .Include(x => x.Taikhoan)
            .Include(x => x.Danhmuc)
            .FirstOrDefaultAsync(x => x.Dinhkyid == id && x.Nguoidungid == userId);
    }

    public async Task<IReadOnlyList<Giaodich>> GetGeneratedHistoryAsync(Giaodichdinhky item, int take = 50)
    {
        var marker = BuildHistoryMarker(item.Dinhkyid);
        return await _dbContext.Giaodiches
            .Include(x => x.Taikhoan)
            .Include(x => x.Danhmuc)
            .Where(x => x.Nguoidungid == item.Nguoidungid &&
                        x.Nguondulieu == AppConstants.GiaoDich.NguonDinhKy &&
                        x.Ghichu != null &&
                        x.Ghichu.Contains(marker))
            .OrderByDescending(x => x.Ngaygiaodich)
            .ThenByDescending(x => x.Ngaytao)
            .Take(take)
            .ToListAsync();
    }

    public async Task<Giaodichdinhky> CreateAsync(int userId, GiaoDichDinhKyFormViewModel model)
    {
        await ValidateAsync(userId, model);
        var startDate = model.Ngaybatdau;
        var nextRun = model.Ngaythuchientieptheo ?? startDate;
        if (nextRun < startDate)
        {
            nextRun = startDate;
        }

        var item = new Giaodichdinhky
        {
            Nguoidungid = userId,
            Taikhoanid = model.Taikhoanid,
            Danhmucid = model.Danhmucid,
            Loaigiaodich = model.Loaigiaodich,
            Sotien = model.Sotien,
            Mota = model.Mota,
            Hinhthucthanhtoan = model.Hinhthucthanhtoan,
            Chuky = model.Chuky,
            Ngaybatdau = startDate,
            Ngayketthuc = model.Ngayketthuc,
            Ngaythuchientieptheo = nextRun,
            Solandatao = 0,
            Trangthai = model.Trangthai,
            Ngaytao = DateTime.Now,
            Ngaycapnhat = DateTime.Now
        };

        _dbContext.Giaodichdinhkies.Add(item);
        await _dbContext.SaveChangesAsync();
        return item;
    }

    public async Task<bool> UpdateAsync(int userId, GiaoDichDinhKyFormViewModel model)
    {
        if (model.Dinhkyid is null)
        {
            return false;
        }

        await ValidateAsync(userId, model);
        var item = await _dbContext.Giaodichdinhkies.FirstOrDefaultAsync(x => x.Dinhkyid == model.Dinhkyid && x.Nguoidungid == userId);
        if (item == null)
        {
            return false;
        }

        item.Taikhoanid = model.Taikhoanid;
        item.Danhmucid = model.Danhmucid;
        item.Loaigiaodich = model.Loaigiaodich;
        item.Sotien = model.Sotien;
        item.Mota = model.Mota;
        item.Hinhthucthanhtoan = model.Hinhthucthanhtoan;
        item.Chuky = model.Chuky;
        item.Ngaybatdau = model.Ngaybatdau;
        item.Ngayketthuc = model.Ngayketthuc;
        item.Ngaythuchientieptheo = model.Ngaythuchientieptheo ?? model.Ngaybatdau;
        item.Trangthai = model.Trangthai;
        item.Ngaycapnhat = DateTime.Now;

        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SetStatusAsync(int id, int userId, bool active)
    {
        var item = await _dbContext.Giaodichdinhkies.FirstOrDefaultAsync(x => x.Dinhkyid == id && x.Nguoidungid == userId);
        if (item == null)
        {
            return false;
        }

        item.Trangthai = active;
        item.Ngaycapnhat = DateTime.Now;
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public static DateOnly CalculateNextRun(DateOnly currentRun, string cycle)
    {
        return cycle switch
        {
            AppConstants.GiaoDichDinhKy.HangNgay => currentRun.AddDays(1),
            AppConstants.GiaoDichDinhKy.HangTuan => currentRun.AddDays(7),
            AppConstants.GiaoDichDinhKy.HaiTuan => currentRun.AddDays(14),
            AppConstants.GiaoDichDinhKy.HangThang => currentRun.AddMonths(1),
            AppConstants.GiaoDichDinhKy.HangQuy => currentRun.AddMonths(3),
            AppConstants.GiaoDichDinhKy.HangNam => currentRun.AddYears(1),
            _ => currentRun.AddMonths(1)
        };
    }

    public static string BuildHistoryMarker(int recurringId)
    {
        return $"[DinhKy:{recurringId}]";
    }

    private async Task ValidateAsync(int userId, GiaoDichDinhKyFormViewModel model)
    {
        if (!AppConstants.GiaoDich.AllTypes.Contains(model.Loaigiaodich) || model.Loaigiaodich == AppConstants.GiaoDich.ChuyenKhoan)
        {
            throw new InvalidOperationException("Giao dịch định kỳ chỉ hỗ trợ Thu hoặc Chi.");
        }

        if (!AppConstants.GiaoDichDinhKy.AllCycles.Contains(model.Chuky))
        {
            throw new InvalidOperationException("Chu kỳ giao dịch định kỳ không hợp lệ.");
        }

        if (model.Ngayketthuc.HasValue && model.Ngayketthuc.Value < model.Ngaybatdau)
        {
            throw new InvalidOperationException("Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");
        }

        var ownsAccount = await _dbContext.Taikhoans.AnyAsync(x => x.Taikhoanid == model.Taikhoanid && x.Nguoidungid == userId && x.Trangthai);
        if (!ownsAccount)
        {
            throw new InvalidOperationException("Tài khoản không hợp lệ.");
        }

        var validCategory = await _dbContext.Danhmucs.AnyAsync(x => x.Danhmucid == model.Danhmucid &&
            (x.Nguoidungid == userId || x.Nguoidungid == null) &&
            x.Trangthai &&
            x.Loaidanhmuc == model.Loaigiaodich);
        if (!validCategory)
        {
            throw new InvalidOperationException("Danh mục không hợp lệ với loại giao dịch.");
        }
    }
}
