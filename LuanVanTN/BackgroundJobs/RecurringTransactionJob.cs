using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;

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
            .Where(x => x.Trangthai && x.Ngaythuchientieptheo <= today)
            .ToListAsync(cancellationToken);

        foreach (var item in dueItems)
        {
            var nextRun = item.Ngaythuchientieptheo ?? today;
            _dbContext.Giaodiches.Add(new Giaodich
            {
                Nguoidungid = item.Nguoidungid,
                Taikhoanid = item.Taikhoanid,
                Danhmucid = item.Danhmucid,
                Loaigiaodich = item.Loaigiaodich,
                Sotien = item.Sotien,
                Ngaygiaodich = today,
                Mota = item.Mota,
                Hinhthucthanhtoan = item.Hinhthucthanhtoan,
                Nguondulieu = "DinhKy",
                Ngaytao = DateTime.Now,
                Ngaycapnhat = DateTime.Now
            });

            item.Solandatao += 1;
            item.Ngaythuchientieptheo = item.Chuky switch
            {
                "Tuan" => nextRun.AddDays(7),
                "Nam" => nextRun.AddYears(1),
                _ => nextRun.AddMonths(1)
            };
            item.Ngaycapnhat = DateTime.Now;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Created {Count} recurring transactions.", dueItems.Count);
    }
}
