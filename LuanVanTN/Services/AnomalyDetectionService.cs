using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class AnomalyDetectionService
{
    private readonly QuanLyTaiChinhDbContext _dbContext;
    private readonly ThongBaoService _thongBaoService;

    public AnomalyDetectionService(QuanLyTaiChinhDbContext dbContext, ThongBaoService thongBaoService)
    {
        _dbContext = dbContext;
        _thongBaoService = thongBaoService;
    }

    public async Task<List<AnomalyAlertViewModel>> DetectAsync(int userId)
    {
        var recent = await _dbContext.Giaodiches
            .Include(x => x.Danhmuc)
            .Where(x => x.Nguoidungid == userId)
            .OrderByDescending(x => x.Ngaygiaodich)
            .ThenByDescending(x => x.Giogiaodich)
            .Take(50)
            .ToListAsync();

        var alerts = new List<AnomalyAlertViewModel>();

        foreach (var transaction in recent)
        {
            var history = await _dbContext.Giaodiches
                .Where(x => x.Nguoidungid == userId &&
                            x.Danhmucid == transaction.Danhmucid &&
                            x.Giaodichid != transaction.Giaodichid &&
                            x.Loaigiaodich == transaction.Loaigiaodich)
                .ToListAsync();

            if (history.Count >= 5 && transaction.Sotien > history.Average(x => x.Sotien) * 3)
            {
                alerts.Add(ToAlert(transaction.Giaodichid, transaction.Ngaygiaodich, transaction.Mota, transaction.Sotien, "Số tiền lớn hơn 3 lần trung bình cùng danh mục.", "Cao"));
            }

            if (transaction.Giogiaodich.HasValue &&
                (transaction.Giogiaodich.Value.Hour >= 23 || transaction.Giogiaodich.Value.Hour <= 5) &&
                transaction.Sotien >= 500_000)
            {
                alerts.Add(ToAlert(transaction.Giaodichid, transaction.Ngaygiaodich, transaction.Mota, transaction.Sotien, "Giao dịch giá trị lớn ngoài khung giờ thông thường.", "Vừa"));
            }

            if (history.Count == 0 && transaction.Sotien >= 2_000_000)
            {
                alerts.Add(ToAlert(transaction.Giaodichid, transaction.Ngaygiaodich, transaction.Mota, transaction.Sotien, "Danh mục mới với số tiền lớn.", "Vừa"));
            }
        }

        foreach (var alert in alerts.Take(5))
        {
            await _thongBaoService.CreateAsync(userId, "Phát hiện giao dịch bất thường", alert.LyDo, "BatThuong", "GiaoDich", (int)alert.Giaodichid);
        }

        return alerts
            .GroupBy(x => new { x.Giaodichid, x.LyDo })
            .Select(x => x.First())
            .ToList();
    }

    private static AnomalyAlertViewModel ToAlert(long id, DateOnly date, string? description, decimal amount, string reason, string severity)
    {
        return new AnomalyAlertViewModel
        {
            Giaodichid = id,
            Ngaygiaodich = date,
            Mota = description ?? "Giao dịch",
            Sotien = amount,
            LyDo = reason,
            MucDo = severity
        };
    }
}
