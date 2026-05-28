using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class MucTieuService
{
    private readonly QuanLyTaiChinhDbContext _dbContext;

    public MucTieuService(QuanLyTaiChinhDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Muctieu>> GetByUserAsync(int userId)
    {
        return _dbContext.Muctieus
            .Where(x => x.Nguoidungid == userId)
            .OrderBy(x => x.Trangthai)
            .ThenBy(x => x.Ngaymuctieu)
            .ToListAsync();
    }

    public Task<Muctieu?> GetAsync(int id, int userId)
    {
        return _dbContext.Muctieus.Include(x => x.Napmuctieus).FirstOrDefaultAsync(x => x.Muctieuid == id && x.Nguoidungid == userId);
    }

    public async Task<Muctieu> CreateAsync(int userId, MucTieuFormViewModel model)
    {
        ValidateGoalType(model.Loaimuctieu);
        ValidateGoalStatus(model.Trangthai);

        var goal = new Muctieu
        {
            Nguoidungid = userId,
            Tenmuctieu = model.Tenmuctieu.Trim(),
            Mota = model.Mota,
            Sotienmuctieu = model.Sotienmuctieu,
            Sotienhientai = model.Sotienhientai,
            Taikhoanlienketid = model.Taikhoanlienketid,
            Ngaybatdau = model.Ngaybatdau,
            Ngaymuctieu = model.Ngaymuctieu,
            Loaimuctieu = model.Loaimuctieu,
            Trangthai = model.Trangthai,
            Ngaytao = DateTime.Now,
            Ngaycapnhat = DateTime.Now
        };

        _dbContext.Muctieus.Add(goal);
        await _dbContext.SaveChangesAsync();
        return goal;
    }

    public async Task<bool> UpdateAsync(int userId, MucTieuFormViewModel model)
    {
        ValidateGoalType(model.Loaimuctieu);
        ValidateGoalStatus(model.Trangthai);

        if (model.Muctieuid is null)
        {
            return false;
        }

        var goal = await GetAsync(model.Muctieuid.Value, userId);
        if (goal == null)
        {
            return false;
        }

        goal.Tenmuctieu = model.Tenmuctieu.Trim();
        goal.Mota = model.Mota;
        goal.Sotienmuctieu = model.Sotienmuctieu;
        goal.Taikhoanlienketid = model.Taikhoanlienketid;
        goal.Ngaybatdau = model.Ngaybatdau;
        goal.Ngaymuctieu = model.Ngaymuctieu;
        goal.Loaimuctieu = model.Loaimuctieu;
        goal.Trangthai = model.Trangthai;
        goal.Ngaycapnhat = DateTime.Now;
        await _dbContext.SaveChangesAsync();
        return true;
    }

    private static void ValidateGoalStatus(string status)
    {
        if (!AppConstants.MucTieu.AllStatuses.Contains(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status), status, "MucTieu.TrangThai khong khop CHECK constraint.");
        }
    }

    private static void ValidateGoalType(string type)
    {
        if (!AppConstants.MucTieu.AllTypes.Contains(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "MucTieu.LoaiMucTieu khong hop le.");
        }
    }

    public Task AddContributionAsync(int userId, NapMucTieuFormViewModel model)
    {
        return AddGoalEntryAsync(userId, model, Math.Abs(model.Sotien));
    }

    public Task WithdrawAsync(int userId, NapMucTieuFormViewModel model)
    {
        return AddGoalEntryAsync(userId, model, -Math.Abs(model.Sotien));
    }

    private async Task AddGoalEntryAsync(int userId, NapMucTieuFormViewModel model, decimal amount)
    {
        if (model.Sotien <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(model.Sotien), "So tien phai lon hon 0.");
        }

        if (model.Ngaynap > DateOnly.FromDateTime(DateTime.Today.AddDays(1)))
        {
            throw new ArgumentOutOfRangeException(nameof(model.Ngaynap), "Ngay ghi nhan khong hop le.");
        }

        _ = await GetAsync(model.Muctieuid, userId) ?? throw new InvalidOperationException("Khong tim thay muc tieu.");

        _dbContext.Napmuctieus.Add(new Napmuctieu
        {
            Muctieuid = model.Muctieuid,
            Nguoidungid = userId,
            Sotien = amount,
            Ngaynap = model.Ngaynap,
            Ghichu = string.IsNullOrWhiteSpace(model.Ghichu) ? null : model.Ghichu.Trim(),
            Ngaytao = DateTime.Now
        });

        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var goal = await GetAsync(id, userId);
        if (goal == null)
        {
            return false;
        }

        _dbContext.Muctieus.Remove(goal);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}
