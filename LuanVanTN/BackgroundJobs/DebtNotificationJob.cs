using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;

namespace QuanLyTaiChinhCaNhan.BackgroundJobs;

public class DebtNotificationJob
{
    private readonly QuanLyTaiChinhDbContext _dbContext;
    private readonly ILogger<DebtNotificationJob> _logger;

    public DebtNotificationJob(QuanLyTaiChinhDbContext dbContext, ILogger<DebtNotificationJob> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var soon = today.AddDays(3);
        var debts = await _dbContext.NoVaymuons
            .Include(x => x.Nguoidung)
                .ThenInclude(x => x.Cauhinhnguoidung)
            .Where(x => x.Ngaydaohan != null &&
                        x.Trangthai != AppConstants.NoVayMuon.DaTra &&
                        x.Ngaydaohan <= soon)
            .ToListAsync(cancellationToken);

        var createdCount = 0;
        foreach (var debt in debts)
        {
            if (debt.Nguoidung.Cauhinhnguoidung?.Batthongbao == false)
            {
                continue;
            }

            var dueDate = debt.Ngaydaohan!.Value;
            var isOverdue = dueDate < today;
            var actionKey = $"NhacNo:{debt.Noid}:{(isOverdue ? "QuaHan" : "SapDenHan")}:{today:yyyyMMdd}";
            var exists = await _dbContext.Thongbaos.AnyAsync(x =>
                x.Nguoidungid == debt.Nguoidungid &&
                x.Loaithongbao == AppConstants.ThongBao.NhacNo &&
                x.Hanhdong == actionKey, cancellationToken);

            if (exists)
            {
                continue;
            }

            _dbContext.Thongbaos.Add(new Thongbao
            {
                Nguoidungid = debt.Nguoidungid,
                Loaithongbao = AppConstants.ThongBao.NhacNo,
                Tieude = isOverdue ? "Khoản nợ đã quá hạn" : "Khoản nợ sắp đến hạn",
                Noidung = isOverdue
                    ? $"Khoản {debt.Tendoitac} đã quá hạn từ ngày {dueDate:dd/MM/yyyy}."
                    : $"Khoản {debt.Tendoitac} sẽ đến hạn vào ngày {dueDate:dd/MM/yyyy}.",
                Loaidoituong = "NoVayMuon",
                Doituongid = debt.Noid,
                Hanhdong = actionKey,
                Dadoc = false,
                Ngaytao = DateTime.Now
            });
            createdCount++;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Created {Count} debt notifications.", createdCount);
    }
}
