using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;

namespace QuanLyTaiChinhCaNhan.Services;

public class ThongBaoService
{
    private readonly QuanLyTaiChinhDbContext _dbContext;

    public ThongBaoService(QuanLyTaiChinhDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Thongbao>> GetByUserAsync(int userId)
    {
        return _dbContext.Thongbaos
            .Where(x => x.Nguoidungid == userId)
            .OrderBy(x => x.Dadoc)
            .ThenByDescending(x => x.Ngaytao)
            .ToListAsync();
    }

    public Task<List<Thongbao>> GetUnreadAsync(int userId, int take = 10)
    {
        return _dbContext.Thongbaos
            .Where(x => x.Nguoidungid == userId && !x.Dadoc)
            .OrderByDescending(x => x.Ngaytao)
            .Take(take)
            .ToListAsync();
    }

    public Task<int> CountUnreadAsync(int userId)
    {
        return _dbContext.Thongbaos.CountAsync(x => x.Nguoidungid == userId && !x.Dadoc);
    }

    public async Task<bool> MarkAsReadAsync(int id, int userId)
    {
        var notification = await _dbContext.Thongbaos.FirstOrDefaultAsync(x => x.Thongbaoid == id && x.Nguoidungid == userId);
        if (notification == null)
        {
            return false;
        }

        notification.Dadoc = true;
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task MarkAllAsReadAsync(int userId)
    {
        await _dbContext.Thongbaos
            .Where(x => x.Nguoidungid == userId && !x.Dadoc)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Dadoc, true));
    }

    public async Task CreateAsync(int userId, string title, string content, string type = AppConstants.ThongBao.ThongTin, string? targetType = null, int? targetId = null, string? action = null)
    {
        if (!AppConstants.ThongBao.All.Contains(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "LoaiThongBao khong khop CHECK constraint.");
        }

        var config = await _dbContext.Cauhinhnguoidungs.FirstOrDefaultAsync(x => x.Nguoidungid == userId);
        if (config?.Batthongbao == false ||
            (type == AppConstants.ThongBao.CanhBaoAI && config?.Batthongbaoai == false))
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(action))
        {
            var exists = await _dbContext.Thongbaos.AnyAsync(x => x.Nguoidungid == userId && x.Hanhdong == action);
            if (exists)
            {
                return;
            }
        }

        _dbContext.Thongbaos.Add(new Thongbao
        {
            Nguoidungid = userId,
            Loaithongbao = type,
            Tieude = title,
            Noidung = content,
            Loaidoituong = targetType,
            Doituongid = targetId,
            Hanhdong = action,
            Dadoc = false,
            Ngaytao = DateTime.Now
        });

        await _dbContext.SaveChangesAsync();
    }
}
