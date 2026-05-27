using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class AIAdvisorService
{
    private readonly QuanLyTaiChinhDbContext _dbContext;

    public AIAdvisorService(QuanLyTaiChinhDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AIAdvisorViewModel> GetCurrentAsync(int userId)
    {
        return new AIAdvisorViewModel
        {
            KhuyenNghiHienTai = await _dbContext.VwKhuyennghihientais
                .Where(x => x.Nguoidungid == userId)
                .OrderByDescending(x => x.Ngaytao)
                .FirstOrDefaultAsync(),
            TinMoiNhat = await _dbContext.VwTintucmoinhats
                .OrderByDescending(x => x.Ngayxuatban)
                .Take(5)
                .ToListAsync(),
            TomTatViMo = await _dbContext.VwTomtatvimo7ngays.ToListAsync()
        };
    }

    public async Task<Khuyennghiai> GenerateFallbackAsync(int userId)
    {
        var totalSpending = await _dbContext.Giaodiches
            .Where(x => x.Nguoidungid == userId && x.Loaigiaodich == "Chi")
            .OrderByDescending(x => x.Ngaygiaodich)
            .Take(30)
            .SumAsync(x => x.Sotien);

        var risk = totalSpending > 20_000_000 ? (short)75 : (short)45;
        var recommendation = new Khuyennghiai
        {
            Nguoidungid = userId,
            Loaikhuyennghi = "CoVanViMo",
            Diemruiro = risk,
            Nhietkett = risk >= 70 ? "Nong" : "OnDinh",
            Tomtatngan = risk >= 70
                ? "Chi tiêu gần đây cao, nên giảm các khoản linh hoạt và tăng dự phòng tiền mặt."
                : "Dòng tiền đang ổn định, có thể duy trì kế hoạch tiết kiệm hiện tại.",
            Mohinhllm = "RuleBasedFallback",
            Trangthai = "Active",
            Ngaytao = DateTime.Now,
            Ngayhethan = DateTime.Now.AddHours(12)
        };

        _dbContext.Khuyennghiais.Add(recommendation);
        await _dbContext.SaveChangesAsync();
        return recommendation;
    }
}
