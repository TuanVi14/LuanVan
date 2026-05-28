using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class DanhMucService
{
    private readonly QuanLyTaiChinhDbContext _dbContext;

    public DanhMucService(QuanLyTaiChinhDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Danhmuc>> GetByUserAsync(int userId, string? type = null, bool includeInactive = false)
    {
        return _dbContext.Danhmucs
            .Include(x => x.Danhmuccha)
            .Where(x => (x.Nguoidungid == null || x.Nguoidungid == userId) &&
                        (type == null || x.Loaidanhmuc == type) &&
                        (includeInactive || x.Trangthai))
            .OrderBy(x => x.Loaidanhmuc)
            .ThenBy(x => x.Tendanhmuc)
            .ToListAsync();
    }

    public Task<Danhmuc?> GetAsync(int id, int userId)
    {
        return _dbContext.Danhmucs
            .Include(x => x.Danhmuccha)
            .FirstOrDefaultAsync(x => x.Danhmucid == id && (x.Nguoidungid == userId || x.Nguoidungid == null));
    }

    public async Task<Danhmuc> CreateAsync(int userId, DanhMucFormViewModel model)
    {
        ValidateType(model.Loaidanhmuc);

        var category = new Danhmuc
        {
            Nguoidungid = userId,
            Tendanhmuc = model.Tendanhmuc.Trim(),
            Loaidanhmuc = model.Loaidanhmuc,
            Danhmucchaid = model.Danhmucchaid,
            Trangthai = model.Trangthai,
            Ngaytao = DateTime.Now
        };

        _dbContext.Danhmucs.Add(category);
        await _dbContext.SaveChangesAsync();
        return category;
    }

    public async Task<bool> UpdateAsync(int userId, DanhMucFormViewModel model)
    {
        ValidateType(model.Loaidanhmuc);

        if (model.Danhmucid is null)
        {
            return false;
        }

        var category = await _dbContext.Danhmucs
            .FirstOrDefaultAsync(x => x.Danhmucid == model.Danhmucid && x.Nguoidungid == userId);
        if (category == null)
        {
            return false;
        }

        category.Tendanhmuc = model.Tendanhmuc.Trim();
        category.Loaidanhmuc = model.Loaidanhmuc;
        category.Danhmucchaid = model.Danhmucchaid;
        category.Trangthai = model.Trangthai;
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
        var category = await _dbContext.Danhmucs.FirstOrDefaultAsync(x => x.Danhmucid == id && x.Nguoidungid == userId);
        if (category == null)
        {
            return false;
        }

        category.Trangthai = isActive;
        await _dbContext.SaveChangesAsync();
        return true;
    }

    private static void ValidateType(string type)
    {
        if (type is not AppConstants.GiaoDich.Thu and not AppConstants.GiaoDich.Chi)
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "LoaiDanhMuc khong hop le.");
        }
    }
}
