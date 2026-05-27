using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class BaoCaoService
{
    private readonly QuanLyTaiChinhDbContext _dbContext;
    private readonly TaiKhoanService _taiKhoanService;
    private readonly ThongBaoService _thongBaoService;

    public BaoCaoService(QuanLyTaiChinhDbContext dbContext, TaiKhoanService taiKhoanService, ThongBaoService thongBaoService)
    {
        _dbContext = dbContext;
        _taiKhoanService = taiKhoanService;
        _thongBaoService = thongBaoService;
    }

    public async Task<DashboardViewModel> GetDashboardAsync(int userId)
    {
        var start = DateOnly.FromDateTime(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1));
        var end = DateOnly.FromDateTime(DateTime.Today);

        var transactions = await _dbContext.Giaodiches
            .Where(x => x.Nguoidungid == userId && x.Ngaygiaodich >= start && x.Ngaygiaodich <= end)
            .ToListAsync();

        var daily = transactions
            .GroupBy(x => x.Ngaygiaodich)
            .OrderBy(x => x.Key)
            .ToList();

        return new DashboardViewModel
        {
            TongThu = transactions.Where(x => x.Loaigiaodich == "Thu").Sum(x => x.Sotien),
            TongChi = transactions.Where(x => x.Loaigiaodich == "Chi").Sum(x => x.Sotien),
            TongSoDu = await _taiKhoanService.GetTotalBalanceAsync(userId),
            ChartLabels = daily.Select(x => x.Key.ToString("dd/MM")).ToList(),
            ThuTheoNgay = daily.Select(x => x.Where(t => t.Loaigiaodich == "Thu").Sum(t => t.Sotien)).ToList(),
            ChiTheoNgay = daily.Select(x => x.Where(t => t.Loaigiaodich == "Chi").Sum(t => t.Sotien)).ToList(),
            NganSachGanDay = await _dbContext.VwNgansaches.Where(x => x.Nguoidungid == userId).Take(5).ToListAsync(),
            ThongBaoMoi = await _thongBaoService.GetUnreadAsync(userId, 5)
        };
    }

    public async Task<object> GetReportAsync(int userId, BaoCaoFilterViewModel filter)
    {
        var transactions = await _dbContext.Giaodiches
            .Include(x => x.Danhmuc)
            .Where(x => x.Nguoidungid == userId && x.Ngaygiaodich >= filter.TuNgay && x.Ngaygiaodich <= filter.DenNgay)
            .ToListAsync();

        return new
        {
            TongThu = transactions.Where(x => x.Loaigiaodich == "Thu").Sum(x => x.Sotien),
            TongChi = transactions.Where(x => x.Loaigiaodich == "Chi").Sum(x => x.Sotien),
            TheoDanhMuc = transactions
                .Where(x => x.Loaigiaodich == "Chi")
                .GroupBy(x => x.Danhmuc.Tendanhmuc)
                .Select(x => new { DanhMuc = x.Key, SoTien = x.Sum(t => t.Sotien) })
                .OrderByDescending(x => x.SoTien)
                .ToList()
        };
    }
}
