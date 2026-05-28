using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.BackgroundJobs;

public class RecurringTransactionJob
{
    private readonly QuanLyTaiChinhDbContext _dbContext;
    private readonly ILogger<RecurringTransactionJob> _logger;

    public RecurringTransactionJob(QuanLyTaiChinhDbContext dbContext, ILogger<RecurringTransactionJob> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var dueItems = await _dbContext.Giaodichdinhkies
            .Where(x => x.Trangthai &&
                        x.Ngaythuchientieptheo <= today &&
                        (x.Ngayketthuc == null || x.Ngayketthuc >= today))
            .ToListAsync(cancellationToken);

        var createdCount = 0;
        foreach (var item in dueItems)
        {
            var scheduledDate = item.Ngaythuchientieptheo ?? today;
            if (item.Ngayketthuc.HasValue && scheduledDate > item.Ngayketthuc.Value)
            {
                item.Trangthai = false;
                item.Ngaycapnhat = DateTime.Now;
                continue;
            }

            var marker = GiaoDichDinhKyService.BuildHistoryMarker(item.Dinhkyid);
            var alreadyCreated = await _dbContext.Giaodiches.AnyAsync(x =>
                x.Nguoidungid == item.Nguoidungid &&
                x.Nguondulieu == AppConstants.GiaoDich.NguonDinhKy &&
                x.Ngaygiaodich == scheduledDate &&
                x.Ghichu != null &&
                x.Ghichu.Contains(marker), cancellationToken);

            if (!alreadyCreated)
            {
                _dbContext.Giaodiches.Add(new Giaodich
                {
                    Nguoidungid = item.Nguoidungid,
                    Taikhoanid = item.Taikhoanid,
                    Danhmucid = item.Danhmucid,
                    Loaigiaodich = item.Loaigiaodich,
                    Sotien = item.Sotien,
                    Ngaygiaodich = scheduledDate,
                    Mota = item.Mota,
                    Hinhthucthanhtoan = item.Hinhthucthanhtoan,
                    Ghichu = $"{marker} Tạo tự động ngày {DateTime.Now:dd/MM/yyyy HH:mm}",
                    Nguondulieu = AppConstants.GiaoDich.NguonDinhKy,
                    Ngaytao = DateTime.Now,
                    Ngaycapnhat = DateTime.Now
                });

                item.Solandatao += 1;
                createdCount++;
            }

            item.Ngaythuchientieptheo = GiaoDichDinhKyService.CalculateNextRun(scheduledDate, item.Chuky);
            item.Ngaycapnhat = DateTime.Now;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Created {Count} recurring transactions from {DueCount} due schedules.", createdCount, dueItems.Count);
    }
}
